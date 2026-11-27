using CommunityToolkit.Maui.Views;

namespace Enherya.Maui.Pages.Video;

[QueryProperty(nameof(NavFrom), nameof(NavFrom))]
public partial class MediaPlayerWebPage : ContentPage
{
    public string NavFrom { get; set; }

    public MediaPlayerWebPage()
    {
        InitializeComponent();

        //mediaPlayer.Source = new WebViewSource new WebViewSource();
        //mediaPlayer.Source = "http://192.168.1.200/video/740915309.mp4";
        mediaPlayer.Source = "https://www.youtube.com/embed/Afm_N-1XWUU?si=QKDlvIlN20ZbYHam";

    }
}