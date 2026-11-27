namespace Enherya.Maui.UserControl;

public partial class FlyoutHeaderControl : ContentView
{
	public FlyoutHeaderControl()
	{
		InitializeComponent();

		if (App.UserLoginInfo != null)
		{
			lblUserName.Text = $"登入者: {App.UserLoginInfo.emp_name}";
			lblUserEmail.Text = $"電子郵件: {App.UserLoginInfo.email}";
		}
	}
}