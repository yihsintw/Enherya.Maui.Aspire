using CommunityToolkit.Mvvm.Input;
using Enherya.Maui.UserControl.Signature;
using Enherya.Maui.PageModels;
using Enherya.Maui.Pages;
//using Enherya.Maui.Pages.Customer;
//using Enherya.Maui.Pages.Order;
using Enherya.Maui.Pages.Video;
using Enherya.Maui.Pages.Pdf;
//using PdfKit;
using System.Windows.Input;

namespace Enherya.Maui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            this.BindingContext = new AppShellViewModel(Navigation);

            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(MedEduPage), typeof(MedEduPage));
            Routing.RegisterRoute(nameof(MedEduFormPage), typeof(MedEduFormPage));


            //Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(MediaPlayerPage), typeof(MediaPlayerPage));
            Routing.RegisterRoute(nameof(MediaPlayerWebPage), typeof(MediaPlayerWebPage));
            //Routing.RegisterRoute(nameof(DrawPad), typeof(DrawPad));
            Routing.RegisterRoute(nameof(DocViewer), typeof(DocViewer));
            Routing.RegisterRoute(nameof(DocWebViewer), typeof(DocWebViewer));


            //SentrySdk.CaptureMessage("Hello Sentry");
        }

        private void Button_Clicked(object sender, EventArgs e)
        {

        }

        
        
    }
}
