using BeautyCoreBase;
using Enherya.Maui.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Enherya.Maui.Services
{
    public class LoginService : ILoginRepository
    {
        string ExecLocation = App.ExecLocation;
        static string AppLocation = "";
        
        static HttpClient client;
        static LoginService()
        {
            client = new HttpClient
            {
                BaseAddress = new Uri(App.GetBaseUrl(""))
            };

            
        }

        

        async Task<UserLoginInfo> ILoginRepository.Login(string appLoc, string username, string password)
        {
            AppLocation = appLoc;

            //ReturnStatus result = new ReturnStatus();
            UserLoginInfo loginInfo = new UserLoginInfo();
            try
            {
                if (Connectivity.Current.NetworkAccess== NetworkAccess.Internet)
                {

                    HttpClient client = new HttpClient();

                    client.BaseAddress =  new Uri(App.GetBaseUrl(""));

                    var path = $"api/Login/?userName={username}&userPassword={password}";
                    HttpResponseMessage response = await client.GetAsync(path);
                    if (response.IsSuccessStatusCode) { 
                        var retVal = await response.Content.ReadFromJsonAsync<UserLoginInfo>();
                        loginInfo = await Task.FromResult(retVal);                       
                    }
                    else
                    {
                        loginInfo.IsLogin = false;
                        loginInfo.Message = response.IsSuccessStatusCode.ToString();                      
                    }
                }

                if (loginInfo == null)
                {
                    loginInfo = new UserLoginInfo
                    {
                        IsSuccess = false,
                        Message = "沒有建入登入組件UserLoginInfo"
                    };
                }
            }
            catch (Exception ex)
            {
                var messagage = ex.Message;
                if (loginInfo == null)
                {
                    loginInfo = new UserLoginInfo();
                }
                loginInfo.IsLogin = false;
                loginInfo.Message = ex.Message;


            }
            return loginInfo;
        }
    }
}
