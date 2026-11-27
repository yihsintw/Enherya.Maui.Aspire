using Syncfusion.Pdf.Graphics;
using System.Runtime.ExceptionServices;

namespace Enherya.Maui
{
    public partial class App : Application
    {
        public App()
        {
            string licenseKey;
            //licenseKey = "Ngo9BigBOggjHTQxAR8/V1NDaF5cWWtCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdnWXZcc3VXQmVeVUN+Wkc="; // For Syncfusion 27.x
            licenseKey = "Ngo9BigBOggjHTQxAR8/V1NNaF5cXmBCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWXpceXRTQ2BcU0RwX0RWYUA="; // For Syncfusion 29.x
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);


            InitializeComponent();

            //AppDomain.CurrentDomain.FirstChanceException += CurrentDomain_FirstChanceException;
            //AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;


            //MainPage = new LoginPage();// NavigationPage(new LoginPage());
            //MainPage = new AppShell();


            AppName = $"元和雅{ExecLocation}行動版";

            //if (Microsoft.Maui.Controls.Shell != null)
            //{

            //)

            //Shell.Current.Title = AppName;

            if (FontStream_Kaiu != null)
            {
                FontKaiu = new PdfTrueTypeFont(FontStream_Kaiu, 12);
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell()
            {
                Title = AppName
            });
            //return new Window(new AppShell() { Title = AppName });
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {

        }
        private void CurrentDomain_FirstChanceException(object sender, FirstChanceExceptionEventArgs e)
        {

            //Debug.WriteLine($"***** Handling Unhandled Exception *****: {e.Exception.Message}");
            // YourLogger.LogError($"***** Handling Unhandled Exception *****: {e.Exception.Message}");
        }
    }
}
