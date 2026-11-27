using BeautyCoreBase;
using BeautyCoreDAL.Models;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using Enherya.Maui.Models;
using Enherya.Maui.PageModels;
using Microsoft.Maui.Graphics.Platform;
using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Core.Carousel;
using Syncfusion.Maui.Core.Internals;
using Syncfusion.Maui.PdfViewer;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Parsing;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using IImage = Microsoft.Maui.IImage;

//using Java.Lang;
//using Android.Service.Controls.Actions;
//using PdfKit;
//using PdfKit;

namespace Enherya.Maui.Pages.Pdf;

[QueryProperty(nameof(FormType), "FormType")]
[QueryProperty(nameof(medEdu), "medEdu")]
[QueryProperty(nameof(CustObj), "CustObj")]
[QueryProperty(nameof(Doc1Obj), "Doc1Obj")]
[QueryProperty(nameof(Doc2Obj), "Doc2Obj")]
[QueryProperty(nameof(FieldNameMappingList), "FieldNameMappingList")]
public partial class DocViewer : ContentPage
{
    Annotation? selectedAnnotation;

    #region "Properties"
    

    private MedEduForm? _MedEduForm 
    { 
        get 
        {
            if (pdfViewModel == null)
                return new MedEduForm();
            else
                return pdfViewModel.medEduForm; 
        } 
        set
        {
            if (pdfViewModel != null)
                pdfViewModel.medEduForm = value;
        }
    }
    public MedEdu? medEdu { get; set; }
    public BeautyCoreDAL.Models.Customer? CustObj { get; set; }
    public Empp010? Doc1Obj { get; set; }
    public Empp010? Doc2Obj { get; set; }
    public string? FormType { get; set; }
    public PdfViewerViewModel? pdfViewModel { get; set; }
    public List<AppFormFieldNameMapping>? FieldNameMappingList { get; set; }
    #endregion

    #region "Constructors"

    public DocViewer()
    {
        InitializeComponent();

        pdfViewModel = (PdfViewerViewModel)this.BindingContext;
        pdfViewModel.DocViewerContent = this;

        // PdfViewer.AnnotationSettings.Ink.BorderWidth = 6;
        // PdfViewer.AnnotationSettings.Ink.Color = new Microsoft.Maui.Graphics.Color(255,0,0);

        // PdfViewer.AnnotationSettings.FreeText.Color = new Microsoft.Maui.Graphics.Color(255,0,0);
        // PdfViewer.AnnotationSettings.FreeText.BorderWidth = 6;

        //((Syncfusion.Maui.PdfViewer.InkAnnotation)e.Signature).BorderWidth = 0.5f;



        /*
        Task.Run(async () =>
        {
            vm.PdfDocumentStream =await SfPdfViewerHelper.GetDocumentStreamFromUrl("http://192.168.1.201/video/abc.pdf");

        });
        */

        //pdfViewer.Source = "https://ecmc.state.co.us/eformHTML/WebReportPDF.aspx?doc_num=403344263&report=Form06A.rdlc&TokenID=d337b8b2-a576-4e6a-8f47-10b068c7e915";//"https://drive.google.com/file/d/13bmb3t9tolgg6f5bkQHO8LIFrxr6Yu1U/view?usp=sharing";
        //Task.Run(async () =>
        //{
        //    //await GetPdfStream("http://192.168.1.200/video/abc.pdf");
        //    await GetPdfFile("http://192.168.1.201/video/abc.pdf");
        //});
    }

    public DocViewer(MedEdu _medEduObj,
        MedEduForm _medEduFormObj,
        BeautyCoreDAL.Models.Customer _custObj,
        Empp010 _doc1Obj,
        Empp010 _doc2Obj,
        List<AppFormFieldNameMapping> _fieldNameMappingList) : this()
    {
        this.medEdu = _medEduObj;
        _MedEduForm = _medEduFormObj;
        _MedEduForm.ImageDataUpdated = false; // 初始化為 false，表示尚未更新圖片數據
        this.CustObj = _custObj;
        this.Doc1Obj = _doc1Obj;
        this.Doc2Obj = _doc2Obj;
        this.FieldNameMappingList = _fieldNameMappingList;
        var baseUrl = App.GetBaseUrl("");

    }

    #endregion


    async Task GetPdfFile(string url)
    {
        //your stored pdf path
        string fileName = FileSystem.Current.AppDataDirectory + "Temp.pdf";
        using (var client = new HttpClient())
        {
            var response = await client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {

                //If we get the success status code, we can download it to the app data directory.
                //var stream = await response.Content.ReadAsStreamAsync();

                var bytes = await response.Content.ReadAsByteArrayAsync();
#if ANDROID
                //ContentResolver resolver = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity.ContentResolver;
                //ContentValues contentValues = new ContentValues();
                //contentValues.Put(MediaStore.IMediaColumns.DisplayName, "Temp.pdf");
                //contentValues.Put(MediaStore.IMediaColumns.MimeType, "application/pdf");
                //contentValues.Put(MediaStore.IMediaColumns.RelativePath, Android.OS.Environment.DirectoryDownloads);
                //Android.Net.Uri uri = resolver.Insert(MediaStore.Downloads.ExternalContentUri, contentValues);
                //Stream outputStream = resolver.OpenOutputStream(uri);
                //await stream.CopyToAsync(outputStream);
#endif



            }
            else
            {
                throw new System.Exception("File not found");
            }
        }



    }

    async Task GetPdfStream(string pdfUrl)
    {
        using (var client = new System.Net.Http.HttpClient())
        {

            var uri = new Uri(pdfUrl);
            var bytes = await client.GetByteArrayAsync(pdfUrl);

            string fileName = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            File.WriteAllBytes(fileName, bytes);
            if (pdfViewModel!=null)
            {
                pdfViewModel.PdfSource = fileName;
            }
        }
    }
    #region "Event Handlers"
    public void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        /*
        pdfViewModel.FormType = "U";
        App.PdfPath = "http://192.168.1.201/video/abc.pdf";
        pdfViewModel.LoadDocument();
        */

        int? medEduFormId = null;// = _MedEduForm.Id;
        if (_MedEduForm != null)
        {
            medEduFormId = _MedEduForm.Id;
        }
        if (medEduFormId.HasValue && pdfViewModel != null)
        {
            if (FormType != null)
            {
                pdfViewModel.FormType = FormType;
            }
            if (medEdu != null)
            {
                pdfViewModel.medEdu = medEdu;
            }
            if (_MedEduForm != null)
            {
                _MedEduForm.ImageDataUpdated = false; // 初始化為 false，表示尚未更新圖片數據
            }
            if (CustObj != null)
            {
                pdfViewModel.CustObj = CustObj;
            }

            if (Doc1Obj != null)
            {
                pdfViewModel.Doc1Obj = Doc1Obj;
            }
            if (Doc2Obj != null)
            {
                pdfViewModel.Doc2Obj = Doc2Obj;
            }
            pdfViewModel.PdfViewer = PdfViewer;
            if (FieldNameMappingList != null)
            {
                pdfViewModel.FieldNameMappingList = FieldNameMappingList;
            }

            Task.Run(async () =>
            {
                await pdfViewModel.LoadDocumentByMedEduFormId(medEduFormId.Value);
            });
        }

    }

    private void ContentPage_NavigatedFrom(object sender, NavigatedFromEventArgs e)
    {
        PdfViewer.UnloadDocument();
    }

    private void PdfViewer_DocumentLoaded(object sender, EventArgs e)
    {
        //pdfViewModel.LoadDocumentFieldsByXfdf();

        PdfViewer.ZoomMode = ZoomMode.FitToWidth;
    }
    #endregion

    #region "Toolbar Buttons"

    public ReturnStatus IsValidatedData()
    {
        ReturnStatus rs = new ReturnStatus();

        //var s = await PdfViewer.stream


        foreach (var field in PdfViewer.FormFields)
        {

        }
        return rs;
    }

    
    [Obsolete]
    async void saveAsButton_Clicked(object sender, EventArgs e)
    {
        ((Button)sender).IsEnabled = false; // Disable the button to prevent multiple clicks


        if (pdfViewModel != null && pdfViewModel.IsSigned)
        {
            pdfViewModel.PhotoTaken = await TakePhoto();
            //var ret = await TakePhoto();
            if (pdfViewModel.PhotoTaken != true)
            {
                ((Button)sender).IsEnabled = true; // Disable the button to prevent multiple clicks

                await Application.Current!.MainPage!.DisplayAlert("系統警告", "請先拍照簽名客戶", "關閉");
                return;
            }
        }

        PdfViewer.AnnotationMode = AnnotationMode.None;

        if (!IsValidatedData().IsSuccess)
        {

        }

        Stream outStream = new MemoryStream();
        //await PdfViewer.SaveDocumentAsync(outStream);
        await PdfViewer.SaveDocumentAsync(outStream);



        ReturnStatus rs = SfPdfViewerHelper.SaveFormFields(ref outStream);
        if (!rs.IsSuccess)
        {
            await Shell.Current.DisplayAlert("系統警告", rs.message, "關閉");
            return;
        }
        try
        {
            if (pdfViewModel != null)
            {
                if (_MedEduForm != null)
                {
                    if (pdfViewModel.IsSigned)
                    {
                        _MedEduForm.IsSigned = true;
                    }
                    if (pdfViewModel.PhotoTaken)
                    {
                        _MedEduForm.ImageDataUpdated = true;
                    }
                }             

                pdfViewModel.UpdateMedEduForm(outStream);
            }
                       
            //�}���x�s����
            /*
            if (pdfViewModel.FileData != null)
            {
                string? filePath = await FileService.SaveAsAsync(pdfViewModel.FileData.FileName, outStream);
                await Application.Current!.MainPage!.DisplayAlert("File saved", $"The file is saved to {filePath}", "OK");
            }
            */
        }
        catch (System.Exception exception)
        {
            ((Button)sender).IsEnabled = true;
            await Application.Current!.MainPage!.DisplayAlert("錯誤", $"檔案未儲存成功. {exception.Message}", "確定");
        }

    }

    //async void exportButton_Clicked(object sender, EventArgs e)
    //{
    //    /*
    //    Stream outStream = new MemoryStream();
    //    await PdfViewer.ExportFormDataAsync(outStream, DataFormat.XFdf);
    //    try
    //    {
    //        if (viewModel.FileData != null)
    //        {
    //            string exportedFormFileName = viewModel.FileData.FileName.Replace(".pdf", ".xfdf");
    //            string? filePath = await FileService.SaveAsAsync(exportedFormFileName, outStream);
    //            await Application.Current!.MainPage!.DisplayAlert("File saved", $"The file is saved to {filePath}", "OK");
    //        }
    //    }
    //    catch (Exception exception)
    //    {
    //        await Application.Current!.MainPage!.DisplayAlert("Error", $"The file is not saved. {exception.Message}", "OK");
    //    }
    //    */
    //}

    private void importButton_Clicked(object sender, EventArgs e)
    {
        /*
         var fileData = await FileService.OpenFile("xfdf");
        if (fileData != null)
        {
            // Handle errors in importing. Please note that the form field names and values in the XFDF file should correspond to the form field names and values in the PDF document.
            // Therefore, not any XFDF file can be imported to any PDF file.
            try
            {
                if (fileData.Stream != null)
                    pdfViewer.ImportFormData(fileData.Stream, DataFormat.XFdf);
            }
            catch (Exception exception)
            {
                await Application.Current!.MainPage!.DisplayAlert("Error", $"The file is not imported. {exception.Message}", "OK");
            }
        }

        var dic = new Dictionary<string, object>
        {
            {"name","�ñЫŶ�"}
        };
         */
    }

    private void deleteButton_Clicked(object sender, EventArgs e)
    {

        if (selectedAnnotation != null)
            PdfViewer.RemoveAnnotation(selectedAnnotation);
        ToggleDeleteOptionVisibility(false);

    }

    void ToggleDeleteOptionVisibility(bool isVisible)
    {
        deleteButton.IsVisible = isVisible;
    }
    #endregion

    private void ContentPage_Loaded(object sender, EventArgs e)
    {

    }

    private void signatureButton_Clicked(object sender, EventArgs e)
    {
        PdfViewer.AnnotationMode = AnnotationMode.Signature;
    }

    private void pdfViewer_AnnotationSelected(object sender, AnnotationEventArgs e)
    {
        selectedAnnotation = e.Annotation;
        ToggleDeleteOptionVisibility(true);
    }

    private void pdfViewer_AnnotationDeselected(object sender, AnnotationEventArgs e)
    {
        if (e.Annotation == selectedAnnotation)
            selectedAnnotation = null;
        ToggleDeleteOptionVisibility(false);
    }

    private void toolSignatureButton_Clicked(object sender, EventArgs e)
    {
        signatureButton.IsVisible = !signatureButton.IsVisible;
    }

    
    private void PdfViewer_SignatureCreated(object sender, SignatureCreatedEventArgs e)
    {
        if (e.Signature != null)
        {
            ((Syncfusion.Maui.PdfViewer.InkAnnotation)e.Signature).BorderWidth = 0.5f;
            //((Syncfusion.Maui.PdfViewer.InkAnnotation)e.Signature).Color = new Color(255,0,0);
            //e.Signature.BorderWidth = 1;

            if (((Syncfusion.Maui.PdfViewer.InkAnnotation)e.Signature).IsSignature)
            {
                if (pdfViewModel != null) {
                    pdfViewModel.IsSigned = true;
                }
            }
        }

        
    }

    private void PdfViewer_SignatureModalViewDisappearing(object sender, EventArgs e)
    {

    }

    private void PdfViewer_SignatureModalViewAppearing(object sender, FormFieldModalViewAppearingEventArgs e)
    {

    }

    // 新增：照相功能
    private async Task<bool> TakePhoto()
    {
        bool ret = false;
        try
        {
            var photo = await MediaPicker.Default.CapturePhotoAsync();
            if (photo != null)
            {

                // 取得照片檔案路徑
                using var stream = await photo.OpenReadAsync();

                // Convert stream to IImage and downsize
                var image = PlatformImage.FromStream(stream);
                if (image != null)
                {
                    // Downsize to 1920px on longest side while maintaining aspect ratio
                    var downsizedImage = image.Downsize(1920f, true);

                    if (_MedEduForm != null && downsizedImage != null)
                    {
                        _MedEduForm.ImageData = null; // 清除之前的圖片數據

                        // Convert downsized image to byte array using JPEG compression
                        using (var memoryStream = new MemoryStream())
                        {
                            await downsizedImage.SaveAsync(memoryStream, ImageFormat.Jpeg, 0.92f);
                            _MedEduForm.ImageData = memoryStream.ToArray();
                            _MedEduForm.ImageDataUpdated = true;
                        }

                        ret = true;
                    }
                }

            }
            
        }
        catch (System.Exception ex)
        {
            await DisplayAlert("錯誤", $"無法拍照: {ex.Message}", "OK");
        }
        return ret;
    }
}
