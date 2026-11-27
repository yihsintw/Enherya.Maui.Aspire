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
<<<<<<< HEAD
            licenseKey = "Ngo9BigBOggjHTQxAR8/V1NNaF5cXmBCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWXpceXRTQ2BcU0RwX0RWYUA="; // For Syncfusion 29.x
=======
            //licenseKey = "Ngo9BigBOggjHTQxAR8/V1NNaF5cXmBCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWXpceXRTQ2BcU0RwX0RWYUA="; // For Syncfusion 29.x
            //31.x
            licenseKey = "Ngo9BigBOggjHTQxAR8/V1JFaF5cXGRCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWH5cdHVXRGBfUEx0WkNWYEg="; // For Syncfusion 31.x
>>>>>>> d87782b (init update)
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
