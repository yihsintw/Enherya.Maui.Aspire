using BeautyCoreBase;
using CommunityToolkit.Mvvm.ComponentModel;
<<<<<<< HEAD
using Enherya.Maui.Models;
using Enherya.Maui.Services;
using Enherya.Maui.UserControl;
using Enherya.Maui.Pages;
using Newtonsoft.Json;
using CommunityToolkit.Mvvm.Input;
=======
using CommunityToolkit.Mvvm.Input;
using Enherya.Maui.Models;
using Enherya.Maui.Pages;
using Enherya.Maui.Services;
using Enherya.Maui.UserControl;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
>>>>>>> d87782b (init update)
//using Enherya.Maui.Pages.Customer;
//using Microsoft.EntityFrameworkCore.Metadata.Internal;
//using Newtonsoft.Json;
//using CommunityToolkit.Mvvm.ComponentModel;
//using MvvmHelpers.Commands;

namespace Enherya.Maui.PageModels
{
    public partial class LoginPageViewModel : BaseViewModel
    {
        public ContentPage LoginPageContent { get; set; }

<<<<<<< HEAD
=======
        public ObservableCollection<string> Locations { get; } = new ObservableCollection<string> { "診內", "診外" };

        public ObservableCollection<string> ClinicLocations { get; } = new ObservableCollection<string> { "台北", "高雄", "台南" };


>>>>>>> d87782b (init update)
        [ObservableProperty]
        string _userName;

        [ObservableProperty]
        string _userPassword = string.Empty;
        [ObservableProperty]
        string _appLocation = string.Empty;
        [ObservableProperty]
        string _execLocation = "診外";

        //public RelayCommand LoginCommand =>  ;

        readonly ILoginRepository loginRepository = new LoginService();
        
        [RelayCommand]
        public async Task Login(Picker loc)
        {
            if (loc.SelectedIndex < 0)
            {
                //App.Current.MainPage.DisplayAlert("提示", "診所地點必須選取", "關閉");
                //loc.Focus();
                return;
            }

            string loginName = UserName;

            if (!string.IsNullOrWhiteSpace(UserName) && !string.IsNullOrWhiteSpace(UserPassword))
            {
                UserLoginInfo loginInfo =  await loginRepository.Login(AppLocation, UserName, UserPassword);
                if (!loginInfo.IsSuccess)
                {
                    App.Current.MainPage.DisplayAlert("警告", loginInfo.Message,"關閉");
                }
                else
                {
                    if (Preferences.ContainsKey(nameof(App.UserLoginInfo)))
                    {
                        Preferences.Remove(nameof(App.UserLoginInfo));
                    }

                    var appSetting = App.appSetting;
                    
                    if (appSetting != null)
                    {
<<<<<<< HEAD
=======
                        appSetting.ExecLocation = this.ExecLocation;
>>>>>>> d87782b (init update)
                        appSetting.AppLocation = this.AppLocation;
                        appSetting.UserName = this.UserName;
                        Preferences.Set(nameof(Setting), JsonConvert.SerializeObject(appSetting));
                        await SettingService.UpdateSetting(appSetting);

                    }

                    string userDetails = JsonConvert.SerializeObject(loginInfo);
                    Preferences.Set(nameof(App.UserLoginInfo), userDetails);
                    App.UserLoginInfo = loginInfo;

                    AppShell.Current.FlyoutHeader = new FlyoutHeaderControl();

                    //登入後到首頁
                    //await Shell.Current.GoToAsync($"//{nameof(HomePage)}");

                    //登入後到衛教訓練
                    
                    var navigationParameter = new Dictionary<string, object>
                    {
                        ["NavFrom"] = "衛教訓練"
                    };


                    await Shell.Current.GoToAsync($"//{nameof(MedEduPage)}",
                                            navigationParameter);






                    //await LoginPageContent.Navigation.PushAsync(new MedEduPage());                     

                    //await LoginPageContent.Navigation.PushAsync(new MedEduPage());
                }
               
                
            }


        }

        /* (Object obj) =>
        {

        });*/

        /*public AsyncCommand LoginCommand1() => new AsyncCommand(() =>
        {
            //Picker picker = (Picker)sender;

            if (true)//(pkrLocation.SelectedIndex == -1)
            {
                return Task.CompletedTask;
            }
            else
            {

                string loc = "";// picker.Items[picker.SelectedIndex];
                switch (loc)
                {
                    case "台北":
                        break;
                    case "高雄":
                        break;
                    case "台南":
                        break;

                    default:
                        break;
                }

            }
        });
        */
        public LoginPageViewModel()
        {
<<<<<<< HEAD
            ExecLocation = App.ExecLocation;
=======
            //ExecLocation = App.ExecLocation;
>>>>>>> d87782b (init update)
        }
    }
}
