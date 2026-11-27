using Enherya.Maui.PageModels;


namespace Enherya.Maui.Pages;

public partial class MedEduPage : ContentPage
{
	public MedEduPage()
	{
		InitializeComponent();
	}

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        //((MedEduViewModel)this.BindingContext).LoadMedEduList();

    }
}