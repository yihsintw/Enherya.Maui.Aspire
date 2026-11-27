using BeautyCoreBase;
using BeautyCoreDAL.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enherya.Maui.Helpers;
using Enherya.Maui.Services;
//using Enherya.Maui.Pages.Customer;
using Syncfusion.Maui.Core.Internals;
using Syncfusion.Maui.PdfViewer;
using Syncfusion.Pdf.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Enherya.Maui.PageModels
{

    public partial class PdfViewerViewModel : ObservableObject
    {
        #region "Properties"
        public bool IsSigned { get; set; } = false;
        public bool PhotoTaken { get; set; } = false;

        public byte[]? ImageData { get; set;}
        public bool ImageDataUpdated { get; set; } = false;

        public string BaseUrl
        {
            get
            {
                return App.GetBaseUrl("");
            }
        }

        public ContentPage? DocViewerContent;
        private PdfFileData? fileData;
        public PdfFileData? FileData
        {
            get { return fileData; }
            set
            {
                if (fileData != value)
                {
                    fileData = value;
                    OnPropertyChanged(nameof(FileData));
                }
            }
        }

        EDocService edocRepository = new EDocService();
        //string _FormType;
        public string? FormType { get; set; } = "E";
        public List<AppFormFieldNameMapping>? FieldNameMappingList { get; set; }

        [ObservableProperty]
        public string? _pdfSource;

        [ObservableProperty]
        public Stream? _pdfDocumentStream;

        public Customer? CustObj { get; set; }
        public Empp010? Doc1Obj { get; set; }
        public Empp010? Doc2Obj { get; set; }
        public MedEdu? medEdu { get; set; }
        public MedEduForm? medEduForm { get; set; }
        public SfPdfViewer? PdfViewer { get; set; }
        #endregion

        public async Task LoadDocumentByMedEduFormId(int id)
        {
            var baseAddress = App.GetBaseUrl("");
            if (!baseAddress.EndsWith("/"))
            {
                baseAddress += "/";
            }
            var path = $"{baseAddress}api/EDoc/DownloadFile/{id}";
            //~path = "http://192.168.1.201/video/abc.pdf";

            var loadedFileStream = await SfPdfViewerHelper.GetDocumentStreamFromUrl(path);

            var pdfHelper = new PdfLoadedFormFillingHelper(
                loadedFileStream,
                FieldNameMappingList);
            pdfHelper.MedEduObj = medEdu;
            pdfHelper.CustObj = CustObj;
            pdfHelper.Doc1Obj = Doc1Obj;
            pdfHelper.Doc2Obj = Doc2Obj;
            PdfDocumentStream = pdfHelper.LoadFormFieldsData();

            FileData = new PdfFileData("form_document.pdf", PdfDocumentStream);

            //LoadDocumentFieldsByXfdf();




        }

        public async void LoadDocument()
        {
            var pdfPath = App.PdfPath;
            if (FormType == "E")
            {
                var assembly = typeof(App).GetTypeInfo().Assembly;
                PdfDocumentStream = SfPdfViewerHelper.GetDocumentStreamFromResource(assembly, pdfPath);

            }
            else
            {
                try
                {
                    PdfDocumentStream = await SfPdfViewerHelper.GetDocumentStreamFromUrl(pdfPath);

                }
                catch (Exception ex)
                {
                    var msg = ex.Message;
                }


            }
        }

        public PdfViewerViewModel()
        {
            /*
            string basePath = "SampleBrowser.Maui.PdfViewer.Samples.Pdf";
            Stream? stream = typeof(PdfViewerViewModel).GetTypeInfo().Assembly.GetManifestResourceStream($"{basePath}.form_document.pdf");
            FileData = new PdfFileData("form_document.pdf", stream);
            */
            //LoadDocument();

        }


        public void LoadDocumentFieldsByXfdf()
        {
            string? custName = "";
            string? docName = "";// = medEdu.DocName + "";
            string? docName2 = "";// = medEdu.DocName2 + "";
            string? itemName = "";// = medEdu.ItemName + "";
            string? custId = "";// = medEdu.CustId + "";
            if (medEdu != null)
            {
                custName = medEdu.CustName + "";
                docName = medEdu.DocName + "";
                docName2 = medEdu.DocName2 + "";
                itemName = medEdu.ItemName + "";
                custId = medEdu.CustId + "";
            }


            string? custEmail = "";
            string? custDobYear = "";
            string? custDobMonth = "";
            string? custDobDay = "";
            string? custGenderMale = "";
            string? custGenderFemale = "";
            if (CustObj != null)
            {
                custEmail = CustObj.Email + "";

                if (CustObj.Birthday.HasValue)
                {
                    custDobYear = CustObj.Birthday.Value.Year.ToString();
                    custDobMonth = CustObj.Birthday.Value.Month.ToString();
                    custDobDay = CustObj.Birthday.Value.Day.ToString();
                    if (CustObj.Sex != null)
                    {
                        switch (CustObj.Sex)
                        {
                            case "M":
                                custGenderMale = "On";
                                break;
                            case "F":
                                custGenderFemale = "On";
                                break;
                            default:
                                break;
                        }
                    }
                }
            }

            IDictionary<string, object> fieldValues = new Dictionary<string, object>{
                {"cust_name",custName},
                {"CustId",custId},
                {"CustEmail", custEmail},
                {"CustGenderMale",custGenderMale},
                {"CustGenderFemale",custGenderFemale},
                {"CustDobYear",custDobYear},
                {"CustDobMonth",custDobMonth},
                {"CustDobDay",custDobDay},
                {"DocName",docName},
                {"item_name",itemName},
                {"DocName2",docName2}
            };

            if (PdfViewer != null)
            {
                SfPdfViewerHelper.LoadFormDataByXfdf(PdfViewer, fieldValues);
                SfPdfViewerHelper.SetFormFields(PdfViewer);
            }

        }

        public async Task<string> GetPdfStream(string pdfUrl)
        {
            var fileName = await edocRepository.GetPdfByUrl(pdfUrl);
            return fileName;
        }

        [RelayCommand]
        async Task PrintDocument()
        {
            if (PdfViewer != null)
            {
                Stream outStream = new MemoryStream();
                await PdfViewer.SaveDocumentAsync(outStream);
                SfPdfViewerHelper.SaveFormFields(ref outStream);
                PdfViewer.LoadDocument(outStream);
                PdfViewer.PrintDocument();
            }

        }

        [RelayCommand]
        async Task ReloadDocument()
        {
            if (PdfViewer != null &&
                DocViewerContent != null &&
                FieldNameMappingList != null)
            {
                var result = await DocViewerContent.DisplayAlert("重新載入文件", "確定重新載入文件?\n(填入的資料會一併清除)", "確定", "取消");
                if (result)
                {
                    if (medEduForm == null)
                    {
                        return;
                    }
                    int? elecDocId = medEduForm.PkeyDoc;
                    if (elecDocId != null)
                    {
                        Stream? downStream = null;
                        var elecDoc = await edocRepository.GetElecDoc(elecDocId.Value);
                        if (elecDoc != null && elecDoc.Data != null)
                        {
                            downStream = new MemoryStream(elecDoc.Data);
                        }
                        /*
                        var baseAddress = App.GetBaseUrl("");
                        var path = $"{baseAddress}/api/EDoc/DownloadElecDocFile/{elecDocId.Value}";
                        downStream = await SfPdfViewerHelper.GetDocumentStreamFromUrl(path);
                        */
                        if (downStream != null)
                        {
                            //PdfViewer.LoadDocument(downStream);
                            var pdfHelper = new PdfLoadedFormFillingHelper(
                                downStream,
                                FieldNameMappingList);

                            pdfHelper.MedEduObj = medEdu;
                            pdfHelper.CustObj = CustObj;
                            pdfHelper.Doc1Obj = Doc1Obj;
                            pdfHelper.Doc2Obj = Doc2Obj;
                            var outStream = pdfHelper.LoadFormFieldsData();
                            PdfViewer.LoadDocument(outStream);
                        }

                        IsSigned = false;
                        medEduForm.IsSigned = false;
                        medEduForm.ImageData = null;
                        medEduForm.ImageDataUpdated = true;
                        medEduForm.HasImageData = false;
                        
                    }
                }
            }
        }

        public async void UpdateMedEduForm(Stream outStream)
        {
            if (medEduForm == null)
            {
                return;
            }
            medEduForm.IsRead = true; ;

            medEduForm.ReadTime = DateTime.Now;
            if (outStream != null)
            {
                if (outStream.GetType() == typeof(MemoryStream))
                {
                    medEduForm.FormData = ((MemoryStream)outStream).ToArray();
                }
                else
                {
                    medEduForm.FormData = BeautyCoreBase.BaseFactory.ConvertStreamToByteArry(outStream);
                }
            }

            int id = medEduForm.Id;
            ReturnStatus rs = await edocRepository.UpdateMedEduForm(id, medEduForm);

            if (rs.IsSuccess)
            {
                int medEduId = medEdu.Id;
                IDictionary<string, object> dic = new Dictionary<string, object>
                {
                    ["MedEduId"] = medEduId,
                    ["medEduObj"] = medEdu
                };

                //await Shell.Current.GoToAsync(nameof(MedEduFormPage), dic);
                if (DocViewerContent != null)
                {
                    await DocViewerContent.Navigation.PopAsync();
                }
            }
            else
            {
                if (DocViewerContent != null)
                {
                    throw new Exception(rs.message);
                }
            }
        }

       


    }
}
