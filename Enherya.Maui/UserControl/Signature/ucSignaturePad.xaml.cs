using CommunityToolkit.Mvvm.Input;

namespace Enherya.Maui.UserControl.Signature;

public partial class ucSignaturePad : Grid
{
	public ucSignaturePad()
	{
		InitializeComponent();

		this.BindingContext = this;
	}

    

	[RelayCommand]
	async Task DrawPad() {
		DrawPad dp = new DrawPad();
        dp.DrawPadCompleted += Dp_DrawPadCompleted;
        dp.DrawPadCanceled += Dp_DrawPadCanceled;
        await Navigation.PushModalAsync(dp);
    }

    private void Dp_DrawPadCanceled(object? sender, EventArgs e)
    {
        //this.Source = null;
    }

    private void Dp_DrawPadCompleted(object? sender, DrawPadEventArgs e)
    {
        var signStream = e.SignatureStream;
		if (signStream != null)
		{
            imgPad.Source = ImageSource.FromStream(() => signStream);
        }
        else
        {
            imgPad.Source = null;
        }
    }

    
}

