using SampleBrowser.Maui.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class BeautyPage : ContentPage
{
    public BeautyPage()
    {
    }

    public static readonly BindableProperty OptionViewProperty = BindableProperty.Create("OptionView", typeof(View), typeof(SampleView));

    private View? busyIndicatorView;

    public View? OptionView
    {
        get
        {
            return (View)GetValue(OptionViewProperty);
        }
        set
        {
            SetValue(OptionViewProperty, value);
        }
    }

    public bool IsCardView { get; set; }

    //
    // Parameters:
    //   view:
    public void SetBusyIndicator(View view)
    {
        busyIndicatorView = view;
    }

    //
    // Summary:
    //     Hooked when sample view disappears
    public virtual void OnDisappearing()
    {
    }

    //
    // Summary:
    //     Hooked when sample view appears
    public virtual void OnAppearing()
    {
    }

    //
    // Parameters:
    //   bounds:
    protected override Size ArrangeOverride(Rect bounds)
    {
        if (busyIndicatorView != null && busyIndicatorView.IsVisible)
        {
            HideBusyIndicator();
        }

        return base.ArrangeOverride(bounds);
    }

    private async void HideBusyIndicator()
    {
        await Task.Delay(100);
        busyIndicatorView.IsVisible = false;
    }

}
