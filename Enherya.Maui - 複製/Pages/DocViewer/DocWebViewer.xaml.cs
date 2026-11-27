using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using Enherya.Maui.PageModels;
using System.Net.Http;
using Enherya.Maui.Models;
using System.Reflection;
using Syncfusion.Pdf.Graphics;

namespace Enherya.Maui.Pages.Pdf;

[QueryProperty(nameof(PdfUrl), "PdfUrl")]
public partial class DocWebViewer : ContentPage
{
    public string PdfUrl { get; set; }


    private DocWebViewerViewModel docWebViwerViewModel;

    public DocWebViewer(DocWebViewerViewModel vm)
    {
        InitializeComponent();

        docWebViwerViewModel = vm;
        this.BindingContext = vm;

        //pdfViewer.Source = "https://ecmc.state.co.us/eformHTML/WebReportPDF.aspx?doc_num=403344263&report=Form06A.rdlc&TokenID=d337b8b2-a576-4e6a-8f47-10b068c7e915";//"https://drive.google.com/file/d/13bmb3t9tolgg6f5bkQHO8LIFrxr6Yu1U/view?usp=sharing";

        
        Task.Run(async () => {
            await GetPdfStream("http://192.168.1.200/video/abc.pdf");
            await GetPdfFile("http://192.168.1.200/video/abc.pdf");
            });
        





    }

    async Task GetPdfStream(string pdfUrl)
    {

        using (var client = new System.Net.Http.HttpClient()) // WebClient
        {

            var uri = new Uri(pdfUrl);
            var bytes = await client.GetByteArrayAsync(pdfUrl);

            string fileName = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            File.WriteAllBytes(fileName, bytes);

            //pdfViewModel.PdfSource = fileName;
        }





    }

    async Task GetPdfFile(string url)
    {
        url = "http://192.168.1.200/video/abc.pdf";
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
                throw new Exception("File not found");
            }
        }



    }

    private readonly MockPdfLoader _loader = new();

    public string GetPdfSource()
    {
        //  Get PDF as byte[] from any source.
        //  It can be a file downloaded via REST request, retrieved from user's local disk, etc.,
        //  or as in this example - retrieved from application resources. 
        //byte[] bytes = _loader.GetPdfFileContent();

        //  Save the data to a file to get the path to the file.
        //  You can then pass the file path to the library.
        var fileName = "";//Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        //File.WriteAllBytes(fileName, bytes);

        //  Return path to PDF file
        return fileName;
    }

    private void ContentPage_NavigatedFrom(object sender, NavigatedFromEventArgs e)
    {
        docWebViwerViewModel.PdfSource = "";
        wv.Reload();
        /*
        WebView? wvObj =  Content as WebView;
        if (wvObj != null)
        {
            wvObj.Source = "";
            wvObj.Reload();
        }
        */


    }

    private async void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        var pdfPath = App.PdfPath;
        if (!pdfPath.Contains("fs="))
        {
            if (pdfPath.Contains("?"))
            {
                pdfPath += "&fs=1";
            }
            else
            {
                pdfPath += "?fs=1";
            }
        }
        if (PdfUrl != null)
        {
            docWebViwerViewModel.PdfSource = PdfUrl;
        }
        else
        {
            docWebViwerViewModel.PdfSource = pdfPath;
        }
            
        /*
        WebView wvObj = new WebView();
        wvObj.Source = pdfPath;
        Content = wvObj;
        wvObj.Reload();
        */
    }

    private void wv_Unfocused(object sender, FocusEventArgs e)
    {

    }

    private void wv_Focused(object sender, FocusEventArgs e)
    {

    }
}

internal class MockPdfLoader
{
    private readonly LoopedList<string> _pdfs = new();

    public MockPdfLoader()
    {
        _pdfs.Add("pdf2.pdf");
        _pdfs.Add("pdf1.pdf");
    }

    public byte[] GetPdfFileContent()
    {
        var name = _pdfs.Next();

        var assembly = Assembly.GetExecutingAssembly();
        string resourceName = assembly
            .GetManifestResourceNames()
            .Single(str => str.EndsWith(name));

        byte[] bytes;
        using (Stream stream = assembly.GetManifestResourceStream(resourceName))
        {
            bytes = new byte[stream.Length];
            stream.Read(bytes, 0, bytes.Length);
        }

        return bytes;
    }
}

public static class HttpClientUtils
{
    public static async Task DownloadFileTaskAsync(this HttpClient client, Uri uri, string FileName)
    {
        using (var s = await client.GetStreamAsync(uri))
        {
            using (var fs = new FileStream(FileName, FileMode.CreateNew))
            {
                await s.CopyToAsync(fs);
            }
        }
    }
}