using CommunityToolkit.Mvvm.Input;
using Enherya.Maui.UserControl.Signature;
using Enherya.Maui.Pages.Customer;
using Enherya.Maui.Pages.Order;
using Enherya.Maui.Pages.Video;
using Enherya.Maui.Pages.Web;
using System.ComponentModel;
using System.Text;
using System.Text.Encodings.Web;
using System.Web;

namespace Enherya.Maui.Pages;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();

		this.BindingContext = this;
	}

	[RelayCommand]
	async Task  NavHealth()
	{
		//Json用法
		var navigationParameter = new Dictionary<string, object>
        {
			{"NavFrom","衛教訓練"}
        };
        //Array用法
        var navigationParameter1 = new Dictionary<string, object>
        {
            ["NavFrom"] = "衛教訓練"
        };

        await Shell.Current.GoToAsync(nameof(MedEduPage)
			, navigationParameter);
		
	}

    [RelayCommand]
    async Task NavSignature()
    {
        await Shell.Current.GoToAsync(nameof(DrawPad));
        
    }

    [RelayCommand]
    async Task NavPdfViewer()   
    {
        await Shell.Current.GoToAsync(nameof(DocViewer));
        //await Navigation.PushModalAsync(new PdfViewer(new ViewModels.PdfViewerViewModel()));
    }

    [RelayCommand]
    async Task NavPdfGoogleDrive()
    {
        App.PdfPath = "https://drive.google.com/file/d/13bmb3t9tolgg6f5bkQHO8LIFrxr6Yu1U/view?usp=sharing";
        await Shell.Current.GoToAsync(nameof(DocWebViewer));
        //await Navigation.PushModalAsync(new PdfViewer(new ViewModels.PdfViewerViewModel()));
    }

    [RelayCommand]
    async Task NavPdfSyncFusionEmbeded()
    {
        var navigationParameter = new Dictionary<string, object>
        {
            {"FormType","E"}
        };
        App.PdfPath = "Enherya.Maui.Assets.ConsentA.pdf";
        await Shell.Current.GoToAsync(nameof(DocViewer), navigationParameter);
    }

    [RelayCommand]
    async Task NavPdfSyncFusionUrl()
    {
        var navigationParameter = new Dictionary<string, object>
        {
            {"FormType","U"}
        };

        var fileName = HttpUtility.UrlEncode("QP-C-04H治療同意書_s.pdf");
        App.PdfPath = $"http://114.34.172.207/forms/{fileName}";
        //App.PdfPath = $"http://192.168.1.200/video/{fileName}";
        //App.PdfPath = "https://www.cgh.org.tw/ec99/rwd1320/allphoto/5000/532.pdf";
        await Shell.Current.GoToAsync(nameof(DocViewer), navigationParameter);
    }


}