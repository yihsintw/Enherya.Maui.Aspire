Imports System.Data
Imports System.IO
Imports System.Text
Imports BeautyCoreDAL
Imports BeautyCoreDAL.Contexts
Imports BeautyCoreDAL.Models
Imports Microsoft.Data
Imports Microsoft.Identity.Client.Cache


Public Class BaseFactory
    Enum enuConnectTarget
        ClinicConn
        EdocConn
    End Enum

    Public Shared db As ClinicContext
    Public Shared dbEDoc As EDocContext
    Public Shared connStr_clinic As String
    Public Shared connStr_edoc As String
    Sub New(dc As ClinicContext, dcEDoc As EDocContext)
        db = dc
        dbEDoc = dcEDoc
    End Sub

#Region "Encrypt/Decrypt"
    Public Shared Function Decode(ByVal a As Object) As String
        Const default_key_value As String = "COGCC"
        Dim result, Key, src As Object
        Dim dest As String = ""
        Dim srcpos, keylen, keypos, offset, srcasc As Object
        Dim tmpsrcasc As Short

        Key = ""
        result = ""
        keypos = 0
        src = a.ToString().Trim()

        If Len(src) > 0 Then
            keylen = Len(Key)

            If Key = "" Then
                Key = default_key_value

            End If

            offset = CType(("&H" & Mid(src, 1, 2).ToString()).ToString(), Short)
            srcpos = 3

            Do
                srcasc = CType(("&H" & Mid(src, srcpos, 2).ToString()).ToString(), Short)
                If keypos < keylen Then
                    keypos = keypos + 1
                Else
                    keypos = 1
                End If
                tmpsrcasc = srcasc Xor Microsoft.VisualBasic.Strings.AscW(Mid(Key, keypos, 1))
                If tmpsrcasc <= offset Then
                    tmpsrcasc = 255 + tmpsrcasc - offset
                Else
                    tmpsrcasc = tmpsrcasc - offset
                End If

                dest = dest & Microsoft.VisualBasic.ChrW(tmpsrcasc)
                offset = srcasc
                srcpos = srcpos + 2
            Loop Until srcpos >= Len(src)
            Decode = dest
        Else
            Decode = ""
        End If


    End Function

    '-------Encode
    Public Shared Function Encrypt(ByVal a As Object) As String
        Dim result, Key, src As Object
        Dim dest As String
        Dim offset, range, keypos, keylen, srcpos As Object
        Dim srcasc As Short


        Const default_key_value As String = "COGCC"

        Key = ""

        result = ""

        keypos = 0
        src = a
        range = 256

        If Len(src) > 0 Then

            keylen = Len(Key)

            If Key = "" Then
                Key = default_key_value
            End If

            Randomize()

            offset = Int(range * Rnd())
            If offset >= 16 Then
                dest = Hex(offset)
            Else
                dest = "0" & Hex(offset)
            End If
            srcpos = 1

            Do
                srcasc = (AscW(Mid(src, srcpos, 1)) + offset) Mod 255
                If keypos < keylen Then
                    keypos = keypos + 1
                Else
                    keypos = 1
                End If

                srcasc = srcasc Xor AscW(Mid(Key, keypos, 1))

                If srcasc >= 16 Then
                    dest = dest & Hex(srcasc)
                Else
                    dest = dest & "0" & Hex(srcasc)
                End If
                offset = srcasc
                srcpos = srcpos + 1
            Loop Until srcpos > Len(src)
            'Encrypt = dest
            Return dest
        Else
            Return ""
        End If
    End Function
#End Region

    'Public Shared Function Login(userName As String, password As String) As UserLoginInfo

    '    'var context = New ApplicationDbContext();

    '    Return New UserLoginInfo()
    'End Function

    Public Shared Function SQLtoLinqCollection(Of T1)(ByVal sql As String, cnstrTarget As enuConnectTarget, Optional cmdTimeout As Integer = 30) As List(Of T1)
        Dim cnstr As String = ""
        Dim retVal As List(Of T1) = Nothing
        Select Case cnstrTarget
            Case enuConnectTarget.ClinicConn
                cnstr = connStr_clinic
            Case enuConnectTarget.EdocConn
                cnstr = connStr_edoc
            Case Else
                cnstr = connStr_edoc
        End Select

        retVal = SQLtoLinqCollection(Of T1)(sql, cnstr, cmdTimeout)

        Return retVal
    End Function

    Public Shared Function PropNameFromDbToSys(nm As String) As String
        Select Case (nm & "").ToLower()
            Case "heal_detail_no"
                Return "HealDetailNo"
            Case Else
                Return nm
        End Select
    End Function

    Public Shared Function SQLtoLinqCollection(Of T1)(ByVal sql As String, cnstr As String, Optional cmdTimeout As Integer = 30) As List(Of T1)
        Dim conn As Microsoft.Data.SqlClient.SqlConnection = Nothing
        If Not String.IsNullOrEmpty(cnstr) Then
            conn = New SqlClient.SqlConnection(cnstr)
        Else
            conn = New SqlClient.SqlConnection(cnstr)
        End If

        Dim cmd As New SqlClient.SqlCommand(sql, conn)
        cmd.CommandTimeout = cmdTimeout
        Dim retVal As List(Of T1) = Nothing
        Try
            retVal = New List(Of T1)
            conn.Open()
            Dim rdr = cmd.ExecuteReader()
            While rdr.Read
                Dim obj As T1 = Activator.CreateInstance(Of T1)()
                retVal.Add(obj)

                For i As Integer = 0 To rdr.FieldCount - 1
                    Try
                        If (rdr.GetName(i) & "").Substring(0, 1) = "!" Then
                            Continue For
                        End If


                        Dim pi = obj.GetType().GetProperty(PropNameFromDbToSys(rdr.GetName(i)))
                        If pi IsNot Nothing Then
                            If rdr(i).GetType() Is GetType(Guid) Then
                                If rdr(i) <> Guid.Empty Then
                                    pi.SetValue(obj, rdr(i), Nothing)
                                End If
                            Else
                                If Not rdr.IsDBNull(i) Then
                                    If pi.PropertyType.FullName.ToLower.Contains("system.char") Then
                                        pi.SetValue(obj, Convert.ToChar(rdr(i)), Nothing)
                                    ElseIf pi.PropertyType.FullName.ToLower.Contains("system.dateonly") Then
                                        pi.SetValue(obj, DateOnly.Parse(rdr(i)), Nothing)
                                    Else
                                        pi.SetValue(obj, rdr(i), Nothing)
                                    End If
                                End If
                            End If
                        End If
                    Catch ex As Exception
                        Trace.WriteLine("DataTableToLINQ:Err:" & ex.Message)
                    End Try
                Next

            End While
            If Not rdr.IsClosed Then
                rdr.Close()
            End If
            rdr = Nothing
        Catch ex As Exception
            Throw New Exception("SQL Script°õ¦æ¿ù»~:" & ex.Message)
        Finally
            If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            conn.Dispose()
            conn = Nothing
        End Try
        Return retVal
    End Function

    Shared Function ConvertStreamToByteArry(inputStream As Stream) As Byte()
        Dim fileData As Byte() = New Byte(inputStream.Length - 1) {}
        Using streamReader As New StreamReader(inputStream)
            For i As Integer = 0 To inputStream.Length - 1
                fileData(i) = CByte(inputStream.ReadByte())
            Next
        End Using
        Return fileData
    End Function
End Class
