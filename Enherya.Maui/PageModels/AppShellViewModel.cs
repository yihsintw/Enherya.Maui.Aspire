using Enherya.Maui.Models;
//using MvvmHelpers.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Enherya.Maui.Pages;
//using Microsoft.EntityFrameworkCore.ChangeTracking;
//using Microsoft.EntityFrameworkCore.Metadata.Internal;
//using Enherya.Maui.Pages.Video;

namespace Enherya.Maui.PageModels
{
    public partial class AppShellViewModel : BaseViewModel
    {
        //AsyncCommand SignOutCommand => new AsyncCommand(SignOut); 
        [RelayCommand]
        async Task SignOut()
        {
            if (Preferences.ContainsKey(nameof(UserInfo)))
            {
                Preferences.Remove(nameof(UserInfo));
            }

            //await Shell.Current.GoToAsync($"{nameof(LoginPage)}");
            

            //foreach (var item in App.Current.Windows)
            //{
            //    App.Current.CloseWindow(item);
            //}
            
            App.Current.MainPage = new AppShell()
            {
                Title = App.AppName
            };


        }

        [RelayCommand]
        async Task NavHome() {
           //await Shell.Current.GoToAsync(nameof(MediaPlayerPage));
            //await Navigation.PushAsync(new MediaPlayerPage());
        }


        public INavigation Navigation { get; set; }
        public AppShellViewModel(INavigation _navigation) {
            Navigation = _navigation;
        }


    }
}
