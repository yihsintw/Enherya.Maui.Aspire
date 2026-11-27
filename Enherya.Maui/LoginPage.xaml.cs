<<<<<<< HEAD
using Enherya.Maui.Services;
using Enherya.Maui.PageModels;
using Newtonsoft.Json;
using System.Reflection;
using Enherya.Maui.Models;
using BeautyCoreDAL.Models;
=======
using BeautyCoreDAL.Models;
using Enherya.Maui.Models;
using Enherya.Maui.PageModels;
using Enherya.Maui.Services;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Reflection;
>>>>>>> d87782b (init update)

namespace Enherya.Maui
{
	public partial class LoginPage : ContentPage
	{
		public LoginPage()
		{
			InitializeComponent();

            //this.BindingContext = vm;

            //lblHeader.Text = $"{App.ExecLocation}行動系統登入";
<<<<<<< HEAD
            lblHeader.Text = $"行動系統登入";

#if DEBUG
            pkrLocation.Items.Insert(0, "本地");
=======
            //lblHeader.Text = $"行動系統登入";
            var vm = (LoginPageViewModel)this.BindingContext;
#if DEBUG
            //pkrLocation.Items.Insert(0, "本地");

            vm.ClinicLocations.Insert(0, "本地");// = new ObservableCollection<string> { "本地","台北", "高雄", "台南" };
            //pkrLocation.SelectedIndex = 0;
>>>>>>> d87782b (init update)

            txtUserName.Text = "liny";
            txtUserPassword.Text = "Pass12345";
#endif


            if (App.appSetting == null)
            {
                Task.Run(async () =>
                {
                    var setting = await SettingService.GetSetting();
                    string appLoc = "";
                    string execLoc = "";
                    string userName = "";

                    if (setting == null)
                    {
                        setting = new Setting();
                        await SettingService.AddSetting(setting);
                    }
                    else
                    {
                        App.appSetting = setting;
                        if (!string.IsNullOrEmpty(setting.AppLocation))
                        {
                            appLoc = setting.AppLocation;
                        }

                        if (!string.IsNullOrEmpty(setting.ExecLocation))
                        {
                            execLoc = setting.ExecLocation;
                        }

                        if (!string.IsNullOrEmpty(setting.UserName))
                        {
                            userName = setting.UserName;
                        }

                    }


                    string strSetting = JsonConvert.SerializeObject(setting);
                    Preferences.Set(nameof(setting), strSetting);

<<<<<<< HEAD
                    var vm = (LoginPageViewModel)this.BindingContext;
=======
                    
>>>>>>> d87782b (init update)

                    if (!string.IsNullOrEmpty(execLoc))
                    {
                        vm.ExecLocation = execLoc;
                    }
<<<<<<< HEAD
                    else
                    {
                        vm.ExecLocation = App.ExecLocation;
                        execLoc = App.ExecLocation;
                    }

                    if (!string.IsNullOrEmpty(appLoc))
                    {
                        vm.AppLocation = appLoc;
                        txtUserName.Focus();
=======
                    
                    if (!string.IsNullOrEmpty(appLoc))
                    {
                        vm.AppLocation = appLoc;
                        //txtUserName.Focus();
>>>>>>> d87782b (init update)
                    }

                    if (!string.IsNullOrEmpty(userName))
                    {
                        vm.UserName = userName;
<<<<<<< HEAD
                        txtUserPassword.Focus();
=======
                        //txtUserPassword.Focus();
>>>>>>> d87782b (init update)
                    }
                }
                );
            }
        }

        public Stream Get_ResourceStream(string ResourceID)
        {

            // Get the assembly that contains the embedded resource 
            // Assembly aAssembly = Assembly.GetEntryAssembly(); - Works for Windows App
            Assembly aAssembly = AppDomain.CurrentDomain.GetAssemblies()
                            .SelectMany(s => s.DefinedTypes
                            .Where(t => t.Name == "App"
                                        && t.BaseType.Equals(typeof(Microsoft.Maui.Controls.Application))
                                )
                            ).FirstOrDefault()?.Assembly
                            ?? throw new Exception("Unable to find the Maui App type. This is required to load embedded resources.");

            // Useful for finding the resource names
            //string[] aNames = aAssembly.GetManifestResourceNames();

            try
            {
                // Attempt to open a stream to the embedded resource
                return aAssembly.GetManifestResourceStream(ResourceID);
            }
            catch (Exception e)
            {
                throw new Exception($"Unable to open a stream to the embedded resource. Check it has been embedded and has the correct ID including prefix. ResourceID: {ResourceID}", e);
            }

        }


        private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {
            Shell.Current.DisplayAlert("訊息", "請跟系統管理員申請帳號", "ok");
        }

<<<<<<< HEAD
=======
        //診所地點改變
>>>>>>> d87782b (init update)
        private void OnPickerSelectedIndexChanged(object sender, EventArgs e)
        {
            Picker picker = (Picker)sender;

<<<<<<< HEAD
=======
            if (picker is null || pkrExecLocation is null)
            {
                return;
            }

>>>>>>> d87782b (init update)
            if (picker.SelectedIndex == -1)
            {
                //boxView.Color = Colors.Black;
            }
            else
            {
                /*
                string colorName = picker.Items[picker.SelectedIndex];
                FieldInfo colorField = typeof(Colors).GetRuntimeField(colorName);
                boxView.Color = (Color)(colorField.GetValue(null));
                */

                string appLoc = pkrLocation.Items[picker.SelectedIndex];
<<<<<<< HEAD

=======
                string execLoc = "";
                if (pkrExecLocation.SelectedIndex > -1)
                {
                    execLoc = pkrExecLocation.Items[pkrExecLocation.SelectedIndex];
                }
>>>>>>> d87782b (init update)
                var appSetting = App.appSetting;
                if (appSetting == null)
                {
                    appSetting = new Models.Setting();
                }

<<<<<<< HEAD
                appSetting.AppLocation = appLoc;
=======
                if (!string.IsNullOrEmpty(execLoc))
                {
                    appSetting.ExecLocation = execLoc;
                }
                if (!string.IsNullOrEmpty(appLoc))
                {
                    appSetting.AppLocation = appLoc;
                }
                //appSetting.AppLocation = appLoc;
                //appSetting.ExecLocation = execLoc;

>>>>>>> d87782b (init update)
                App.appSetting = appSetting;


                //string strSetting = Preferences.Get(nameof(Models.Setting), "");
                //if (!string.IsNullOrEmpty(strSetting))
                //{
                //    var setting = JsonConvert.DeserializeObject<Setting>(strSetting);
                //    setting.AppLocation = appLoc;

                //}
                Preferences.Set(nameof(Setting), JsonConvert.SerializeObject(appSetting));


                Task.Run(async () =>
                {
                    await SettingService.UpdateSetting(appSetting);
                }
                );



            }
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            if (pkrLocation.SelectedIndex < 0)
            {
                DisplayAlert("提示", "診所地點必須選取", "關閉").ContinueWith(c => {
                    //pkrLocation.Focus();
                });
                return;
            }


        }

        private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
        {


            ((LoginPageViewModel)this.BindingContext).LoginPageContent = this;
        }

<<<<<<< HEAD
=======
        //診內/診外
>>>>>>> d87782b (init update)
        private void pkrExecLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            Picker picker = (Picker)sender;

<<<<<<< HEAD
=======
            if (picker is null || pkrLocation is null)
            {
                return; 
            }
>>>>>>> d87782b (init update)
            if (picker.SelectedIndex == -1)
            {
                //boxView.Color = Colors.Black;
            }
            else
            {
                string execLoc = picker.Items[picker.SelectedIndex];
<<<<<<< HEAD

=======
                string appLoc = "";
                if (pkrLocation is not null && pkrLocation.SelectedIndex > -1)
                {
                    appLoc = pkrLocation.Items[pkrLocation.SelectedIndex];
                }
                   
>>>>>>> d87782b (init update)
                var appSetting = App.appSetting;
                if (appSetting == null)
                {
                    appSetting = new Models.Setting();
                }

<<<<<<< HEAD
                appSetting.ExecLocation = execLoc;
=======
                if (!string.IsNullOrEmpty(execLoc))
                {
                    appSetting.ExecLocation = execLoc;
                }
                if (!string.IsNullOrEmpty(appLoc))
                {
                    appSetting.AppLocation = appLoc;
                }
                //appSetting.ExecLocation = execLoc;
                //appSetting.AppLocation = appLoc;

>>>>>>> d87782b (init update)
                App.appSetting = appSetting;
                App.ExecLocation = execLoc;

                Preferences.Set(nameof(Setting), JsonConvert.SerializeObject(appSetting));


                Task.Run(async () =>
                {
                    await SettingService.UpdateSetting(appSetting);
                }
                );

<<<<<<< HEAD
=======
                var vm = (LoginPageViewModel)this.BindingContext;
                //vm.ExecLocation = execLoc;
                var ss = vm.ExecLocation;

>>>>>>> d87782b (init update)


            }
        }
    }
}