using CommunityToolkit.Maui.Views;
using Syncfusion.Pdf.Graphics;
using System.ComponentModel;

namespace Enherya.Maui.Pages.Video;

[QueryProperty(nameof(NavFrom), nameof(NavFrom))]
[QueryProperty(nameof(PdfUrl), nameof(PdfUrl))]
public partial class MediaPlayerPage : ContentPage, IQueryAttributable
{
    public string NavFrom { get; set; }
    public string PdfUrl { get; set; }

    public MediaPlayerPage()
    {
        InitializeComponent();

        mediaElement.Source = MediaSource.FromUri(new Uri("http://192.168.1.201/video/740915309.mp4"));//.FromFile("D:\\InetPub\\Video\\740915309.mp4");
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        /*
        if (query != null) {
            if (query.Count > 0) {
                if (query.ContainsKey("navFrom"))
                {
                    NavFrom = (string)query["NavFrom"];
                    this.Title = $"{NavFrom}¼½©ñ";
                                  }
            }
            
        }
        */

    }

    private void ContentPage_NavigatedFrom(object sender, NavigatedFromEventArgs e)
    {
        this.mediaElement.Stop();
        NavFrom = "";
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        string mediaPath;
        switch (NavFrom)
        {
            case "½Ã±Ð«Å¶Ç":
                //mediaPath = "http://192.168.1.200/video/video_1.mp4";
                mediaPath = "http://114.34.172.207/video/video_1.mp4";

                this.mediaElement.Source = MediaSource.FromUri(new Uri($"{PdfUrl}"));
                this.mediaElement.Play();
                break;
            default:
                //mediaPath = "http://192.168.1.200/video/740915309.mp4";
                mediaPath = "http://114.34.172.207/video/video_2.mp4";
                this.mediaElement.Source = MediaSource.FromUri(new Uri($"{mediaPath}"));
                break;
        }
    }
}