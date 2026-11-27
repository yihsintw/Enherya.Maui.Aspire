using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enherya.Maui.Models;
using BeautyCoreBase;
using System.Reflection;
using Syncfusion.Pdf.Graphics;

namespace Enherya.Maui
{
    public partial class App
    {
        /// <summary>
        /// App用在什麼地方?診內/診外
        /// </summary>
        public static string ExecLocation = Models.ExecLocations.診外;
        /// <summary>
        /// 保存App設定值
        /// </summary>
        public static Setting? appSetting;
        public static UserInfo? UserInfo;// = new UserInfo();
        /// <summary>
        /// 目前登入者的使用者資訊
        /// </summary>
        public static UserLoginInfo? UserLoginInfo;// = new UserLoginInfo();
        
        
        public static string AppName = "";
        public static string ApiBaseUrl = "";
        public static string PdfPath = "";

        #region "Connection String"
        public static string BaseUrl = "http://localhost:22858";
        static string BaseUrl_I = "http://localhost:22858";
        //台北
        static string BaseUrl_Taipei = "http://114.34.172.207:9305";
        static string BaseUrl_Taipei_I = "http://192.168.10.108:9305";

        //高雄
        static string BaseUrl_Kaohsiung = "http://59.120.249.115:9305";
        static string BaseUrl_Kaohsiung_I = "http://192.168.1.58:9305";

        //台南
        static string BaseUrl_Tainan = "http://211.22.241.27:9305";
        static string BaseUrl_Tainan_I = "http://192.168.22.12:9305";
        
        static Stream? FontStream_Kaiu = Assembly.GetExecutingAssembly().GetManifestResourceStream("Enherya.Maui.Resources.Fonts.kaiu.ttf");

        public static PdfTrueTypeFont? FontKaiu = null;
        #endregion

        public static string GetBaseUrl(string appLoc = "")
        {
            if (string.IsNullOrEmpty(appLoc))
            {
                if (appSetting !=null && appSetting.AppLocation !=null)
                {
                    appLoc = appSetting.AppLocation;
                }
                
            }

            string baseUrl = "";
            switch (ExecLocation)
            {
                case Models.ExecLocations.診外:
                    switch (appLoc)
                    {
                        case Models.AppLocations.本地:
//#if IOS
//                            baseUrl = BaseUrl;                        
//#else
//                            baseUrl = "http://localhost:9305/api/";
//#endif
                            baseUrl = BaseUrl;
                            break;
                        case Models.AppLocations.台北:
                            baseUrl = BaseUrl_Taipei;
                            break;
                        case Models.AppLocations.高雄:
                            baseUrl = BaseUrl_Kaohsiung;
                            break;
                        case Models.AppLocations.台南:
                            baseUrl = BaseUrl_Tainan;
                            break;
                        default:
                            baseUrl = BaseUrl;
                            break;
                    }
                    break;
                default:
                    switch (appLoc)
                    {
                        case Models.AppLocations.本地:
                            baseUrl = BaseUrl_I;
                            break;
                        case Models.AppLocations.台北:
                            baseUrl = BaseUrl_Taipei_I;
                            break;
                        case Models.AppLocations.高雄:
                            baseUrl = BaseUrl_Kaohsiung_I;
                            break;
                        case Models.AppLocations.台南:
                            baseUrl = BaseUrl_Tainan_I;
                            break;
                        default:
                            baseUrl = BaseUrl_I;
                            break;
                    }
                    break;
            }

            App.ApiBaseUrl = baseUrl;

            return baseUrl;
        }
    }
}
