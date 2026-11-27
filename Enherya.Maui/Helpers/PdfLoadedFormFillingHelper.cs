using System.IO;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Parsing;
using Syncfusion.Pdf.Xfa;
using BeautyCoreDAL.Models;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;
using System.Reflection;
using Enherya.Maui;
using System.ComponentModel;

public class PdfLoadedFormFillingHelper
{
    public Customer? CustObj { get; set; }
    public Empp010? Doc1Obj { get; set; }
    public Empp010? Doc2Obj { get; set; }
    //Public heal_detail DetailObj {get; set;}
    public MedEdu? MedEduObj { get; set; }
    public Stream? PdfStream { get; set; }
    public List<AppFormFieldNameMapping>? FieldNameMapping { get; set; }

    public PdfLoadedFormFillingHelper()
    {

    }

    public PdfLoadedFormFillingHelper(Stream sender,
        List<AppFormFieldNameMapping> _fieldNameMapping)
    {

        FieldNameMapping = _fieldNameMapping;
        PdfStream = sender;
    }

    public Stream? LoadFormFieldsData()
    {
        var retVal  = new MemoryStream();
        var loadedDoc = new PdfLoadedDocument(PdfStream);
        PdfFont? font = App.FontKaiu;
        DateTime _date = DateTime.Now;
        int _year = _date.Year;
        int _month = _date.Month;
        int _day = _date.Day;
        int _hour = _date.Hour;
        int _minute = _date.Minute; 

        if (font == null)
        {
            font = new PdfCjkStandardFont(PdfCjkFontFamily.HeiseiMinchoW3, 12);
        }

        if (loadedDoc.Form != null)
        {
            var loadedForm = loadedDoc.Form;
            PdfLoadedFormFieldCollection fieldCollection = loadedForm.Fields;

            foreach (var field in fieldCollection)
            {
                if (field.GetType() == typeof(PdfLoadedTextBoxField))
                {
                    PdfLoadedTextBoxField? txtField = field as PdfLoadedTextBoxField;
                    if (txtField!=null)
                    {
                        txtField.Font = font;
                    }
                }
                else if(field.GetType() == typeof(PdfLoadedCheckBoxField))
                {
                    PdfLoadedCheckBoxField? chkField = field as PdfLoadedCheckBoxField;
                    if (chkField != null)
                    {
                        chkField.Font = font;
                    }
                }
            }

            if (FieldNameMapping != null)
            {
                foreach (var item in FieldNameMapping)
                {
                    try
                    {
                        String appFieldName = item.AppFieldName;
                        String formFieldName = item.FormFieldName;
                        string? formFieldValue = item.FormFieldValue;
                        //object? formFieldValue = null;

                        /*
                        switch (appFieldName) {
                            case "@年":
                                formFieldValue = _year;
                                break;
                            case "@月":
                                formFieldValue = _month;
                                break;
                            case "@日":
                                formFieldValue = _day;
                                break;
                            case "@時":
                                formFieldValue = _hour;
                                break;
                            case "@分":
                                formFieldValue = _minute;
                                break;            
                        }
                        
                        if (MedEduObj != null)
                        {
                            switch (appFieldName)
                            {
                                case "客戶病歷號碼":
                                    formFieldValue = MedEduObj.CustId;
                                    break;
                                case "客戶姓名":
                                    formFieldValue = MedEduObj.CustName;
                                    break;
                                case "療程代碼":
                                    formFieldValue = MedEduObj.HealDetailNo;
                                    break;
                                case "療程項目":
                                    formFieldValue = MedEduObj.ItemName;
                                    break;
                                case "醫生1姓名":
                                    formFieldValue = MedEduObj.DocName;
                                    break;
                                case "醫生2姓名":
                                    formFieldValue = MedEduObj.DocName2;
                                    break;
                                default:
                                    break;
                            }

                        }

                        if (CustObj != null)
                        {
                            switch (appFieldName)
                            {
                                case "客戶生日":
                                    if (CustObj.Birthday.HasValue)
                                    {

                                        DateTime dob = CustObj.Birthday.Value.ToDateTime(new TimeOnly(0, 0, 0));
                                        formFieldValue = dob.ToString("yyyy年MM月dd日");
                                    }
                                    break;
                                case "客戶生日日":
                                    if (CustObj.Birthday.HasValue)
                                    {
                                        formFieldValue = CustObj.Birthday.Value.Day.ToString();
                                    }
                                    break;
                                case "客戶生日月":
                                    if (CustObj.Birthday.HasValue)
                                    {
                                        formFieldValue = CustObj.Birthday.Value.Month.ToString();
                                    }
                                    break;

                                case "客戶生日年":
                                    if (CustObj.Birthday.HasValue)
                                    {
                                        formFieldValue = CustObj.Birthday.Value.Year.ToString();
                                    }
                                    break;

                                case "客戶地址":
                                    formFieldValue = CustObj.Address;
                                    break;

                                case "客戶性別":
                                    switch (CustObj.Sex)
                                    {
                                        case "F":
                                            formFieldValue = "女";
                                            break;
                                        case "M":
                                            formFieldValue = "男";
                                            break;
                                        default:
                                            break;
                                    }
                                    break;
                                case "客戶性別女":
                                    switch (CustObj.Sex)
                                    {
                                        case "F":
                                            formFieldValue = true;
                                            break;
                                        case "M":
                                            formFieldValue = false;
                                            break;
                                        default:
                                            break;
                                    }
                                    break;
                                case "客戶性別男":
                                    switch (CustObj.Sex)
                                    {
                                        case "F":
                                            formFieldValue = false;
                                            break;
                                        case "M":
                                            formFieldValue = true;
                                            break;
                                        default:
                                            break;
                                    }
                                    break;
                                default:
                                    break;
                            }


                        }
                        */
                        
                        PdfLoadedField? loadedField = null;
                        if (fieldCollection.TryGetField(formFieldName, out loadedField))
                        {
                            if (loadedField.GetType() == typeof(PdfLoadedTextBoxField))
                            {
                                //TextBoxField
                                PdfLoadedTextBoxField? txtField = loadedField as PdfLoadedTextBoxField;
                                if (txtField != null)
                                {
                                    var fontSize = txtField.Font.Size;

                                    txtField.Font = font;
                                    txtField.ToolTip = appFieldName;

                                    if (formFieldValue != null)
                                    {
                                        txtField.Text = formFieldValue as string;
                                        txtField.Flatten = true;
                                    }

                                }

                            }
                            else if (loadedField.GetType() == typeof(PdfLoadedCheckBoxField))
                            {
                                //CheckBoxField
                                PdfLoadedCheckBoxField? chkField = loadedField as PdfLoadedCheckBoxField;

                                if (chkField != null)
                                {
                                    chkField.Font = font;
                                    if (formFieldValue != null)
                                    {
                                        bool bolVal = false;
                                        formFieldValue = formFieldValue.ToLower();
                                        switch(formFieldValue){
                                            case "on":
                                                bolVal = true;
                                                break;
                                            case "true":
                                                bolVal = true;
                                                break;
                                        }
                                        chkField.Checked = bolVal;
                                        chkField.Flatten = true;
                                    }

                                }

                            }
                            else if (loadedField.GetType() == typeof(PdfLoadedSignatureField))
                            {
                                PdfLoadedSignatureField? signField = loadedField as PdfLoadedSignatureField;
                                if (signField != null)
                                {
                                
                                }
                            }
                        }


                    }
                    catch (Exception ex)
                    {

                        var msg = ex.Message;
                    }


                }
            }

            loadedDoc.Save(retVal);
            loadedDoc.Close();
        }
        else
        {
            retVal = PdfStream as MemoryStream;
        }

        return retVal;
    }

}
