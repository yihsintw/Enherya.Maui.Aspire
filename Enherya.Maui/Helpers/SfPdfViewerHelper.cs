//using Android.Graphics;
using BeautyCoreBase;
using BitMiracle.LibTiff.Classic;
using Enherya.Maui;
//using Maui.PDFView;
using Syncfusion.Maui.PdfViewer;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Interactive;
using Syncfusion.Pdf.Parsing;
using Syncfusion.Pdf.Security;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

public class SfPdfViewerHelper
{

    //string fieldName = "", fieldValue = "";
    StringBuilder fieldData = new StringBuilder();

    public SfPdfViewerHelper()
    {
        fieldData = new StringBuilder();
    }

    public SfPdfViewerHelper AddField(string fieldName, string fieldValue)
    {
        fieldData.Append(string.Format("<field name=\"{0}\"><value>{1}</value></field>", fieldName, fieldValue));
        return this;
    }

    public SfPdfViewerHelper AddFields(IDictionary<string,object> fields)
    {
        foreach (var field in fields) {
            fieldData.Append(string.Format("<field name=\"{0}\"><value>{1}</value></field>", field.Key, field.Value));
        }
        return this;
    }

    public string GetXfdfData()
    {
        string bData = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><xfdf xmlns=\"http://ns.adobe.com/xfdf/\" xml:space=\"preserve\"><fields>\r\n";
        string eData = "</fields></xfdf>";
        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.Append(bData);
        stringBuilder.Append(fieldData);
        stringBuilder.Append(eData);
        return stringBuilder.ToString();
    }

    public static void LoadFormDataByXfdf(SfPdfViewer pdfViewer, IDictionary<string, object> fieldValues)
    {
        try
        {
            var helper = new SfPdfViewerHelper();
            helper.AddFields(fieldValues);
            Byte[] byteArray = Encoding.UTF8.GetBytes(helper.GetXfdfData());
            using (MemoryStream stream = new MemoryStream(byteArray))
            {   
                pdfViewer.ImportFormData(stream, DataFormat.XFdf);
                
                //var loadedDoc = new PdfLoadedDocument(stream1);
                //loadedDoc.Form.Flatten = true;
                //loadedDoc.Save(stream1);
                //loadedDoc.Close(true);
                //loadedDoc.Dispose();
                //pdfViewer.LoadDocument(stream1);
                
            }
        }
        catch (Exception ex)
        {

            var msg = ex.Message;
        }
        
    }

    public static FormField? FindField(SfPdfViewer pdfViewer, string fieldName,object? fieldValue = null)
    {
        FormField? retVal = null;
        foreach (var field in pdfViewer.FormFields)
        {
            if (field.Name.ToLower()==fieldName.ToLower())
            {
                retVal = field;
                if (fieldValue != null)
                {
                    if (field.GetType() == typeof(Syncfusion.Maui.PdfViewer.TextFormField))
                    {
                        ((Syncfusion.Maui.PdfViewer.TextFormField)field).Text = (string)fieldValue;
                    }
                    else if (field.GetType() == typeof(Syncfusion.Maui.PdfViewer.ComboBoxFormField))
                    {
                        ((Syncfusion.Maui.PdfViewer.ComboBoxFormField)field).SelectedItem = (string)fieldValue;
                    }
                    else if (field.GetType() == typeof(Syncfusion.Maui.PdfViewer.CheckboxFormField))
                    {
                        ((Syncfusion.Maui.PdfViewer.CheckboxFormField)field).IsChecked = (Boolean)fieldValue;
                    }
                }

                break;
            }
        }
        return retVal;
    }

    public static void SetFieldControlValues(SfPdfViewer pdfViewer, IDictionary<string,object> fieldValues)
    {
        
        foreach (var field in pdfViewer.FormFields)
        {
            if (fieldValues.Any(f => f.Key.ToLower()==field.Name.ToLower()))
            {
                if (field.GetType() == typeof(Syncfusion.Maui.PdfViewer.TextFormField))
                {
                    ((Syncfusion.Maui.PdfViewer.TextFormField)field).Text = (string)fieldValues[field.Name];
                }
                else if (field.GetType() == typeof(Syncfusion.Maui.PdfViewer.ComboBoxFormField))
                {
                    ((Syncfusion.Maui.PdfViewer.ComboBoxFormField)field).SelectedItem = (string)fieldValues[field.Name];
                }
                else if (field.GetType() == typeof(Syncfusion.Maui.PdfViewer.CheckboxFormField))
                {
                    ((Syncfusion.Maui.PdfViewer.CheckboxFormField)field).IsChecked = (Boolean)fieldValues[field.Name];
                }
            }
        }
        
    }

    public static async Task<Stream> GetDocumentStreamFromUrl(string url)
    {
        HttpClient client = new HttpClient();
        HttpResponseMessage response = await client.GetAsync(url);
        Stream stream = await response.Content.ReadAsStreamAsync();
        return stream;
    }

    public static Stream? GetDocumentStreamFromResource(Assembly assembly, string pdfFullPath)
    {
        Stream? s = assembly.GetManifestResourceStream(pdfFullPath);
        return s;
    }

    public static async void LoadDocumentFromUrl(SfPdfViewer pdfViewer,string url)
    {
        Stream stream = await GetDocumentStreamFromUrl(url);
        pdfViewer.DocumentSource = stream;
    }

    public static void SetFormFields(SfPdfViewer pdfViewer)
    {
        foreach (FormField item in pdfViewer.FormFields)
        {
            if (item.GetType() == typeof(TextFormField))
            {

                TextFormField field = (TextFormField)item;
                try
                {
                    var fieldName = field.Name;
                    switch (fieldName)
                    {
                        case "CustName":
                            //field.Text = "測試中文顯示";
                            //field.Text += " ";
                            //field.SetValue("Text", "測試中文顯示");
                            //field.FlattenOnSave = true;
                            field.Text += "";
                            field.ReadOnly = true;
                            break;
                        case "ItemName":
                            //field.Text += " ";
                            //field.SetValue("Text", "測試中文顯示");
                            //field.FlattenOnSave = true;
                            field.Text += "";
                            field.ReadOnly = true;
                            break;
                        case "DocName":
                            field.Text += "";
                            field.ReadOnly = true;
                            break;
                        case "DocName2":
                            field.Text += "";
                            field.ReadOnly = true;
                            break;
                        default:
                            field.Text += "";
                            if (!string.IsNullOrEmpty(field.Text))
                            {
                                //field.ReadOnly = true;
                            }
                            break;
                    }
                    
                }
                catch (Exception ex)
                {
                    var msg = ex.Message;
                }
                
            }
            
        }

    }

    public static ReturnStatus ValidateFieldData(PdfLoadedForm form)
    {
        ReturnStatus rs = new ReturnStatus();
        rs.IsSuccess = true;
        /*
        List<PdfSignatureValidationResult> results;
        bool isvalid = form.Fields.ValidateSignatures(out results);
        
        if (isvalid)
           rs.IsSuccess = true;
        else
        {
            rs.IsSuccess = false;
            rs.message = "必要簽名欄位必須完成才能儲存文件";  
        }
        *

        /*
        foreach (var item in form.Fields)
        {
            if (item.GetType() == typeof(PdfLoadedSignatureField))
            {
                PdfLoadedSignatureField field = (PdfLoadedSignatureField)item;
                if(field.Required) {
                    if (!field.IsSigned)
                    {
                        rs.IsSuccess = false;
                        rs.message = $"必要簽名欄位({field.ToolTip})必須完成才能儲存文件";  
                        break;                                        }
                }
            }
        }
        */

        return rs;
    }
    public static ReturnStatus SaveFormFields(ref Stream outStream)
    {
        ReturnStatus rs = new ReturnStatus();

        using (PdfLoadedDocument pdfDocument = new PdfLoadedDocument(outStream))
        {

            rs = ValidateFieldData(pdfDocument.Form);
            if (rs.IsSuccess)
            {
                return rs;
            }


            //pdfDocument.Form.Flatten = true;
            foreach (var item in pdfDocument.Form.Fields)
            {

                if (item.GetType() == typeof(PdfLoadedTextBoxField))
                {
                    PdfLoadedTextBoxField field = (PdfLoadedTextBoxField)item;
                    try
                    {
                        var fieldName = field.Name;
                        if (!string.IsNullOrWhiteSpace(field.Text))
                        {
                            PdfFont? font = App.FontKaiu;
                            if (font == null)
                            {
                                var fontSize = field.Font.Size;
                                font = new PdfCjkStandardFont(PdfCjkFontFamily.HeiseiMinchoW3, fontSize);
                            }
                            field.Font = font;
                            field.ReadOnly = false;
                            field.Text += "";
                            field.Flatten = true;
                        }                    
                    }
                    catch (Exception ex)
                    {
                        var msg = ex.Message;
                        rs.message = ex.Message;
                        rs.IsSuccess = false;

                        return rs;
                    }


                }

            }

            pdfDocument.Save(outStream);
            pdfDocument.Close();
        }
        return rs;
    }





}

