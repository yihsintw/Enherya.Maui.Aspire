using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Syncfusion.Maui.Core.Hosting;
using Enherya.Maui.PageModels;
//using Enherya.Maui.ViewModels;
//using Enherya.Maui.Pages;
//using Enherya.Maui.Pages.Video;
//using Maui.PDFView;
//using Enherya.Maui.Views.Web;
//using Syncfusion.Maui.Core.Hosting;
//using Enherya.Maui.Views.Customer;
namespace Enherya.Maui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            var app = builder.UseMauiApp<App>();
            
            app.UseSentry(options => {
                options.Dsn = "https://f30e19578fb66415da9a6a31458fa9ec@o4508414238457856.ingest.us.sentry.io/4508414249992192";
                options.Debug = true;
                options.TracesSampleRate = 1.0;
            });

            app.ConfigureSyncfusionCore()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("brandsregular.otf", "FAB");
                fonts.AddFont("freesolid.otf", "FAS");
                fonts.AddFont("freeregular.otf", "FAR");
                fonts.AddFont("Arial Unicode MS.ttf", "arial");
            });

            app.UseMauiCommunityToolkitMediaElement()
            .UseMauiCommunityToolkit();
            

            app.Services.AddMauiBlazorWebView();
            
            app.Services.AddTransient<DocWebViewerViewModel>();
#if DEBUG
            app.Services.AddBlazorWebViewDeveloperTools();
            app.Logging.AddDebug();
            
#endif
            return app.Build();
        }
    }
}