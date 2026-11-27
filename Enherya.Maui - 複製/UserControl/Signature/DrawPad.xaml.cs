using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Core.Views;
using CommunityToolkit.Maui.Views;
using System.Collections.ObjectModel;

namespace Enherya.Maui.UserControl.Signature;

public partial class DrawPad : ContentPage
{
    public ObservableCollection<IDrawingLine> Lines { get; set; } = new ObservableCollection<IDrawingLine>();


    public DrawPad()
	{
		InitializeComponent();

        BindingContext = this;

        var padWidth = (int)DeviceDisplay.Current.MainDisplayInfo.Width - 10;
        var padHeight = (int)DeviceDisplay.Current.MainDisplayInfo.Height - 50;

        if (DeviceDisplay.Current.MainDisplayInfo.Orientation == DisplayOrientation.Portrait)
        {
            DrawingLine item = new DrawingLine
            {
                Points = [
                 new PointF { X = 5, Y = 0 },
                 new PointF { X = padWidth, Y = 0 },
                 new PointF { X = padWidth, Y = padHeight },
                 new PointF { X = 5, Y = padHeight },
                 new PointF { X = 5, Y = 0 }
                 ]
            };
            item.LineColor = Colors.LightCoral;
            item.LineWidth = 3;
            Lines.Add(item);
        }
        else if (DeviceDisplay.Current.MainDisplayInfo.Orientation == DisplayOrientation.Landscape)
        {
            DrawingLine item = new DrawingLine
            {
                Points = [
                 new PointF {X=25, Y=220 },
                 new PointF { X = 800, Y = 220 },
                 new PointF { X = 800, Y = 220 },
                 new PointF { X = 800, Y = 220 }
                ]
            };
            item.LineColor = Colors.LightCoral;
            item.LineWidth = 3;
            Lines.Add(item);
        }

        
            
    }

    async void btnCancel_Clicked(object sender, EventArgs e)
    {
        Lines.Clear();
        DrawPadCanceled?.Invoke(this, EventArgs.Empty);
        await Navigation.PopModalAsync();
    }

    private void btnClear_Clicked(object sender, EventArgs e)
    {
        Lines.Clear();
    }

    private async Task dvPad_DrawingLineCompleted(object sender, DrawingLineCompletedEventArgs e)
    {
        //var stream = await e.LastDrawingLine.GetImageStream(400, 200, Colors.Gray.AsPaint());

    }

    async void btnConfirm_Clicked(object sender, EventArgs e)
    {
        Stream stream = null;
        Lines.RemoveAt(0);

        if (Lines.Count > 0)
        {
            if (DeviceDisplay.Current.MainDisplayInfo.Orientation == DisplayOrientation.Portrait)
            {
                stream = await DrawingView.GetImageStream(Lines, new Size(400, 600), Colors.Gray);
            }
            else if (DeviceDisplay.Current.MainDisplayInfo.Orientation == DisplayOrientation.Landscape)
            {
                stream = await DrawingView.GetImageStream(Lines, new Size(600, 400), Colors.Gray);
            }
            else
            {
                stream = await DrawingView.GetImageStream(Lines, new Size(400, 600), Colors.Green);
            }
            //drawingImage.Source = ImageSource.FromStream(() => stream);
            
        }
        DrawPadEventArgs drawPadEventArg = new DrawPadEventArgs { SignatureStream = stream };
        DrawPadCompleted?.Invoke(this, drawPadEventArg);

        await Navigation.PopModalAsync();

    }

    protected virtual void OnDrawPadCompleted(DrawPadEventArgs e)
    {
        EventHandler<DrawPadEventArgs> handler = DrawPadCompleted;
        if (handler != null)
        {
            handler(this, e);
        }
    }

    public event EventHandler<DrawPadEventArgs> DrawPadCompleted;
    public event EventHandler DrawPadCanceled;
}



public class DrawPadEventArgs : EventArgs
{
    public Stream? SignatureStream { get; set; }
}