using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Enherya.Maui.PageModels
{
    public partial class DocWebViewerViewModel : ObservableObject
    {
        [ObservableProperty]
        public string? _pdfSource;

        [ObservableProperty]
        public Stream? _pdfDocumentStream; 

        public DocWebViewerViewModel()
        {
            
        }

        public async Task<Stream?> LoadDocumentFromUrl(string url)
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(url);
            PdfDocumentStream = await response.Content.ReadAsStreamAsync();
            return PdfDocumentStream;
        }
    }
}
