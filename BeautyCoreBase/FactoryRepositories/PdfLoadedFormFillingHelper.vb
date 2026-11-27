Imports System.IO
Imports Syncfusion.Pdf.Graphics
Imports Syncfusion.Pdf.Parsing
Imports Syncfusion.Pdf.Xfa
Imports BeautyCoreDAL.Models

Public Class PdfLoadedFormFillingHelper
{
    Public customer CustObj {Get; Set;} 
    Public empp010 Doc1Obj {Get; Set;} 
    Public empp010 Doc2Obj {Get; Set;}
    Public MedEdu MedEduObj {Get; Set;}
    Public Stream PdfStream {Get; Set;}
    Public List(Of AppFormFieldNameMapping) FieldNameMapping {Get; Set;}

    Public PdfLoadedFormFillingHelper() {
    }
    

    Sub New(sender As Stream, _fieldNameMapping As List(Of AppFormFieldNameMapping), _medEduObj As MedEdu)
        Me.New()
        FieldNameMapping = _fieldNameMapping
        MedEduObj = _medEduObj
        PdfStream = sender
    End Sub

    Public Function LoadFormFieldsData() As Stream
        Dim retVal As New MemoryStream()
        Dim loadedDoc As New PdfLoadedDocument(PdfStream)
        If loadedDoc.Form IsNot Nothing Then
            Dim loadedForm = loadedDoc.Form
            Dim fieldCollection As PdfLoadedFormFieldCollection = loadedForm.Fields
            For Each item In FieldNameMapping
                Dim appFieldName As String = item.AppFieldName
                Dim formFieldName As String = item.FormFieldName
                Dim formFieldValue As Object = Nothing

                If MedEduObj IsNot Nothing Then
                    Select Case appFieldName
                        Case "客戶姓名"
                            formFieldValue = MedEduObj.CustName
                        Case "療程代碼"
                            formFieldValue = MedEduObj.heal_detail_no
                        Case "療程項目"
                            formFieldValue = MedEduObj.ItemName
                        Case "醫生1姓名"
                            formFieldValue = MedEduObj.DocName
                        Case "醫生2姓名"
                            formFieldValue = MedEduObj.DocName2
                    End Select
                End If

                If CustObj IsNot Nothing Then
                    Select Case appFieldName
                        Case "客戶生日"
                            If CustObj.birthday.HasValue Then
                                formFieldValue = CustObj.birthday.Value.ToString("yyyy年mm月dd日")
                            End If
                        Case "客戶生日日"
                            If CustObj.birthday.HasValue Then
                                formFieldValue = CustObj.birthday.Value.ToString("dd")
                            End If
                        Case "客戶生日月"
                            If CustObj.birthday.HasValue Then
                                formFieldValue = CustObj.birthday.Value.ToString("MM")
                            End If
                        Case "客戶生日年"
                            If CustObj.birthday.HasValue Then
                                formFieldValue = CustObj.birthday.Value.ToString("yyyy")
                            End If
                        Case "客戶地址"
                            formFieldValue = CustObj.address
                        Case "客戶性別"
                            Select Case CustObj.sex
                                Case "F"
                                    formFieldValue = "女"
                                Case "M"
                                    formFieldValue = "男"
                            End Select
                        Case "客戶性別女"
                            Select Case CustObj.sex
                                Case "F"
                                    formFieldValue = "On"
                                Case "M"
                                    formFieldValue = ""
                            End Select
                        Case "客戶性別男"
                            Select Case CustObj.sex
                                Case "F"
                                    formFieldValue = ""
                                Case "M"
                                    formFieldValue = "On"
                            End Select
                    End Select
                End If
                If formFieldValue IsNot Nothing Then
                    Dim loadedField As PdfLoadedField = Nothing
                    If fieldCollection.TryGetField(formFieldName, loadedField) Then
                        If TypeOf (loadedField) Is PdfLoadedTextBoxField Then
                            'TextBoxField
                            Dim txtField As PdfLoadedTextBoxField = loadedField
                            Dim font As PdfFont = New PdfCjkStandardFont(PdfCjkFontFamily.HeiseiMinchoW3, 11)
                            With txtField
                                .Font = font

                                .Text = formFieldValue
                                .Flatten = True
                            End With
                        End If

                    End If
                End If

            Next

            loadedDoc.Save(retVal)
            loadedDoc.Close()
        Else
            retVal = PdfStream
        End If

        Return retVal
    End Function

}
