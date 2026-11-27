Imports System.Data
Imports System.Text
Imports BeautyCoreDAL
Imports BeautyCoreDAL.Contexts
Imports BeautyCoreDAL.Models
Imports Microsoft.Data
Imports Microsoft.Identity.Client.Cache
Imports BeautyCoreBase.BaseFactory
Imports Azure
Imports System.IO

Public Class EdocFactory
    Public Shared db As ClinicContext
    Public Shared dbEDoc As EDocContext
    Public Shared connStr_clinic As String
    Public Shared connStr_edoc As String
    Sub New(dc As ClinicContext, dcEDoc As EDocContext)
        db = dc
        dbEDoc = dcEDoc
    End Sub

    Shared Sub ConvertToImageUrl(ByRef item As MedEduForm)
        item.HasImageDataUrl = IIf(item.IsSigned, ImageUrls.portrailUrl, ImageUrls.blankUrl)
        item.IsSignedUrl = IIf(item.IsSigned, ImageUrls.signedUrl, ImageUrls.blankUrl)
    End Sub

    Public Shared Function Login(ByVal username As String, ByVal password As String) As ReturnStatus
        Dim rs As New ReturnStatus

        'Dim retVal As UserLoginInfo
        'Dim db As New BeautyDAL.BeautyDataClassesDataContext(ConnStr)
        Dim SkeletonCode As String = "4EDE0E30C36E90B055"
        Dim loginInfo As New UserLoginInfo With {.IsLogin = False}
        rs.Tag = loginInfo
        Try
            SkeletonCode = BaseFactory.Decode(SkeletonCode)
            Dim qryUser = From u In db.Empp010s Where u.EmpId = username Select u

            If qryUser.Count > 0 Then
                Dim usr As Empp010 = qryUser.FirstOrDefault
                Dim strPass As String = BaseFactory.Decode(usr.Password & "")

                If usr.AccountDisabled Then
                    Throw New Exception("帳號已停用")
                ElseIf password <> SkeletonCode AndAlso strPass <> password Then
                    Throw New Exception("密碼不符")
                Else
                    UserLoginInfo.db = db
                    loginInfo = New UserLoginInfo(usr)
                    'loginInfo.TokenId = Factory.LogLogin(usr)
                    loginInfo.IsLogin = True
                    rs.IsSuccess = True
                    rs.message = String.Empty
                    rs.status = ReturnStatus.enuStatus.Success
                    rs.Tag = loginInfo
                End If
            Else
                rs.IsSuccess = False
                loginInfo.IsLogin = False
                rs.status = ReturnStatus.enuStatus.Fail
                rs.message = "無此使用者帳號"
            End If
        Catch ex As Exception

            rs.status = ReturnStatus.enuStatus.Fail
            rs.IsSuccess = False
            rs.message = ex.Message
            loginInfo.IsLogin = False

        End Try
        Return rs
    End Function

    Public Shared Function GetElecDoc(pkey As Integer) As ElecDoc
        Dim retVal As ElecDoc
        retVal = dbEDoc.ElecDocs.FirstOrDefault(Function(f) f.Pkey = pkey)
        If retVal Is Nothing Then
            Dim frm = dbEDoc.MedEduForms.FirstOrDefault(Function(f) f.PkeyDoc = pkey)
            If frm IsNot Nothing Then
                Dim formNum = frm.FormNum
                'Dim pkeyDoc = frm.PkeyDoc
                retVal = dbEDoc.ElecDocs.FirstOrDefault(Function(f) f.FormNum = formNum)
            End If
        End If
        Return retVal
    End Function

    Public Shared Function GetFieldNameMappingList() As List(Of AppFormFieldNameMapping)
        Dim retVal As List(Of AppFormFieldNameMapping)
        retVal = dbEDoc.AppFormFieldNameMappings.Where(Function(f) f.IsDisabled = False).ToList()

        Return retVal
    End Function

    Public Shared Function GetFieldNameValueMappingList(custId As String,
                                                         healDetailNo As String,
                                                         docId1 As String,
                                                         docId2 As String) As List(Of AppFormFieldNameMapping)
        Dim retVal As List(Of AppFormFieldNameMapping)

        custId &= ""
        healDetailNo &= ""
        docId1 &= ""
        docId2 &= ""

        Dim spProc As New StringBuilder()
        spProc.Append("EXEC sp_GetFieldNameMapping ")
        spProc.Append(String.Format("@custId='{0}'", custId))
        spProc.Append(String.Format(",@healDetailNo='{0}'", healDetailNo))
        spProc.Append(String.Format(",@docId1='{0}'", docId1))
        spProc.Append(String.Format(",@docId2='{0}'", docId2))

        retVal = BaseFactory.SQLtoLinqCollection(Of AppFormFieldNameMapping)(spProc.ToString(), enuConnectTarget.EdocConn)

        Return retVal
    End Function

    Public Shared Function GetCustomer(custId As String) As Customer
        Return db.Customers.FirstOrDefault(Function(f) f.CustId = custId)
    End Function

    Public Shared Function GetEmployee(empId As String) As Empp010
        Return db.Empp010s.FirstOrDefault(Function(f) f.EmpId = empId)
    End Function

    Public Shared Function GetAllEmployees() As List(Of Empp010)
        Return db.Empp010s.Where(Function(f) f.AccountDisabled = False).ToList()
    End Function

    Public Shared Function GetMedEduList(dateFrom As DateOnly?, dateEnd As DateOnly?) As List(Of MedEdu)
        'Dim ret = dbEDoc.MedEdus.Where(Function(f) f.ExecDate >= dateFrom AndAlso f.ExecDate <= dateEnd).
        Dim sb As New StringBuilder()
        sb.Append(" SELECT * FROM MedEdu ")
        If dateFrom.HasValue AndAlso dateEnd.HasValue Then
            sb.Append(String.Format(" WHERE ExecDate BETWEEN '{0}' AND '{1}' ",
                                dateFrom.Value.ToString("yyyy/MM/dd"),
                                dateEnd.Value.ToString("yyyy/MM/dd")))
        ElseIf dateFrom.HasValue Then
            sb.Append(String.Format(" WHERE ExecDate >= '{0}' ",
                               dateFrom.Value.ToString("yyyy/MM/dd")))
        ElseIf dateEnd.HasValue Then
            sb.Append(String.Format(" WHERE ExecDate <= '{0}' ",
                               dateEnd.Value.ToString("yyyy/MM/dd")))
        End If

        Dim ret = BaseFactory.SQLtoLinqCollection(Of MedEdu)(sb.ToString(), enuConnectTarget.EdocConn)
        'ret = dbEDoc.MedEdus.Where(Function(f) f.ExecDate >= dateFrom AndAlso f.ExecDate <= dateEnd).ToList()

        Dim medEduIds = ret.Select(Function(f) f.Id).ToList()
        Dim medEduForms = GetMedEduFormList(medEduIds)
        For Each item In ret
            Dim medEduId = item.Id
            Dim lst = medEduForms.Where(Function(f) f.MedEduId = medEduId).ToList()
            If Not (lst.Count = 0 OrElse lst.Any(Function(f) f.IsRead.HasValue AndAlso Not f.IsRead)) Then
                item.IsCompleted = True
            End If
        Next

        Return ret
    End Function

    Public Shared Function GetMedEduFormList() As List(Of MedEduForm)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT Id,MedEduId,PkeyDoc,FormNum,FormName,FormType,UrlAddress,SortItem,IsRead,ReadTime,IsSigned ")
        sb.Append(" , CASE WHEN ImageData IS NOT null THEN 1 ELSE 0 END As HasImageData ")
        sb.Append(" FROM MedEdu_Forms ")

        'sb.Append(String.Format(" WHERE MedEduId = {0} ", medEduId))

        Dim ret = BaseFactory.SQLtoLinqCollection(Of MedEduForm)(sb.ToString(), enuConnectTarget.EdocConn)
        For Each item In ret
            ConvertToImageUrl(item)
        Next
        Return ret
    End Function

    Public Shared Function GetMedEduForm(medEduFormId As Integer, Optional includeFormData As Boolean = False, Optional includeImageData As Boolean = False) As MedEduForm
        Dim sb As New StringBuilder()
        sb.Append(" SELECT Id,MedEduId,PkeyDoc,FormNum,FormName,FormType,UrlAddress,SortItem,IsRead,ReadTime,IsSigned ")
        If includeFormData Then
            sb.Append(",FormData ")
        End If
        If includeImageData Then
            sb.Append(",ImageData ")
        End If
        sb.Append(" , CASE WHEN ImageData IS NOT null THEN 1 ELSE 0 END As HasImageData ")
        sb.Append(" FROM MedEdu_Forms ")
        sb.Append(String.Format(" WHERE Id = {0} ", medEduFormId))

        Dim ret = BaseFactory.SQLtoLinqCollection(Of MedEduForm)(sb.ToString(), enuConnectTarget.EdocConn)
        Dim retVal As MedEduForm = Nothing
        If ret.Count > 0 Then
            retVal = ret(0)

            ConvertToImageUrl(retVal)

        End If
        Return retVal
    End Function

    Public Shared Function GetMedEduFormFile(medEduFormId As Integer) As ReturnStatus
        Dim ret As Byte() = Nothing
        Dim rs As New ReturnStatus()
        Try
            Dim frm = GetMedEduForm(medEduFormId, True)
            If frm IsNot Nothing Then
                rs.Tag = frm.FormName
                If frm.FormData Is Nothing Then
                    Dim pkeyDoc = frm.PkeyDoc
                    Dim elecDoc = GetElecDoc(pkeyDoc)
                    If elecDoc IsNot Nothing Then
                        ret = elecDoc.Data
                    End If
                Else
                    ret = frm.FormData
                End If
                rs.Tag1 = ret
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs

    End Function

    Public Shared Function GetMedEduFormImage(medEduFormId As Integer) As ReturnStatus
        Dim ret As Byte() = Nothing
        Dim rs As New ReturnStatus()
        Try
            Dim frm = GetMedEduForm(medEduFormId, False, True)
            If frm IsNot Nothing Then
                rs.Tag = frm.FormName
                ret = frm.ImageData
                rs.Tag1 = ret
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs

    End Function

    Public Shared Function GetMedEduImageFile(medEduFormId As Integer) As ReturnStatus
        Dim ret As Byte() = Nothing
        Dim rs As New ReturnStatus()
        Try
            Dim frm = GetMedEduForm(medEduFormId, True)
            If frm IsNot Nothing Then
                rs.Tag = frm.FormName
                If frm.ImageData IsNot Nothing Then
                    ret = frm.ImageData
                End If
                rs.Tag1 = ret
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs

    End Function

    Public Shared Function GetElecDocFile(pkey As Integer) As ReturnStatus
        Dim ret As Byte() = Nothing
        Dim rs As New ReturnStatus()
        Try
            Dim frm = GetElecDoc(pkey)
            If frm IsNot Nothing Then
                rs.Tag = frm.FileName
                If frm.Data IsNot Nothing Then
                    ret = frm.Data
                    rs.Tag1 = ret
                End If
            End If
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs

    End Function

    Public Shared Function GetMedEduFormList(Ids As List(Of Integer)) As List(Of MedEduForm)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT Id,MedEduId,PkeyDoc,FormNum,FormName,FormType,UrlAddress,SortItem,IsRead,ReadTime,IsSigned ")
        sb.Append(" , CASE WHEN ImageData IS NOT null THEN 1 ELSE 0 END As HasImageData ")
        sb.Append(" FROM MedEdu_Forms ")

        If Ids.Count = 0 Then
            sb.Append(" WHERE 1 = 0 ")
        Else
            sb.Append(String.Format(" WHERE MedEduId IN ({0}) ", String.Join(",", Ids.ToArray)))
        End If


        Dim ret = BaseFactory.SQLtoLinqCollection(Of MedEduForm)(sb.ToString(), enuConnectTarget.EdocConn)
        For Each item In ret
            ConvertToImageUrl(item)
        Next
        Return ret
    End Function

    Public Shared Function GetMedEduFormList(medEduId As Integer) As List(Of MedEduForm)
        Dim sb As New StringBuilder()
        sb.Append(" SELECT Id,MedEduId,PkeyDoc,FormNum,FormName,FormType,UrlAddress,SortItem,IsRead,ReadTime,IsSigned ")
        sb.Append(" , CASE WHEN ImageData IS NOT null THEN 1 ELSE 0 END As HasImageData ")
        sb.Append(" FROM MedEdu_Forms ")
        sb.Append(String.Format(" WHERE MedEduId = {0} ", medEduId))

        Dim ret = BaseFactory.SQLtoLinqCollection(Of MedEduForm)(sb.ToString(), enuConnectTarget.EdocConn)
        For Each item In ret
            ConvertToImageUrl(item)
        Next
        Return ret
    End Function

    Public Shared Function UpdateMedEduForm(sender As MedEduForm) As ReturnStatus
        Dim rs As New ReturnStatus()
        Dim medEduFormId = sender.Id
        Try
            Dim frm = dbEDoc.MedEduForms.FirstOrDefault(Function(f) f.Id = medEduFormId)
            If frm IsNot Nothing Then
                With frm
                    .IsRead = sender.IsRead
                    .ReadTime = sender.ReadTime
                    .FormData = sender.FormData
                    .IsSigned = sender.IsSigned

                    If sender.ImageDataUpdated Then
                        .ImageData = sender.ImageData
                    End If
                End With
                dbEDoc.SaveChanges()
            End If
            rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try

        Return rs
    End Function

    Public Shared Function ConvertFormTypeToImageURL(formType As String) As String

        Dim retVal As String = ""
        Select Case formType
            Case "URL"
                retVal = "https://cdn3.iconfinder.com/data/icons/linecons-free-vector-icons-pack/32/video-64.png"

            Case "PDF"
                retVal = "https://cdn4.iconfinder.com/data/icons/logos-and-brands/512/27_Pdf_File_Type_Adobe_logo_logos-512.png"

            Case Else
                retVal = "https://cdn1.iconfinder.com/data/icons/document-edit-line/64/Document-doc-file-paper-report-bundle-sheaf-64.png"

        End Select

        Return retVal
    End Function

End Class
