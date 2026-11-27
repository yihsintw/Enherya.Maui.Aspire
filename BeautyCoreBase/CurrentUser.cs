using BeautyCoreDAL.Models;

namespace BeautyCoreBase
{

    public class CurrentUser
    {
        public static ClinicContext db;

        private bool isLogin = false;
        private static CurrentUser _instance = null;
        public static string ConnStr;
        public CurrentUser()
        {

        }

        public CurrentUser(string username)
        {

        }

        /// <summary>
    /// 取得目前使用者物件
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
        public static CurrentUser instance()
        {
            if (_instance is null)
            {
                _instance = new CurrentUser();
            }
            return _instance;
        }

        private UserLoginInfo _loginInfo;
        public UserLoginInfo LoginInfo
        {
            get
            {
                return _loginInfo;
            }
            set
            {
                _loginInfo = value;
            }
        }

        /// <summary>
    /// 登出
    /// </summary>
    /// <remarks></remarks>
        // Public Sub LogOut()
        // isLogin = False
        // If LoginInfo IsNot Nothing AndAlso LoginInfo.TokenId.HasValue Then
        // Factory.LogLogout(LoginInfo.TokenId)
        // End If
        // _loginInfo = Nothing
        // End Sub

        /// <summary>
    /// 登入驗證
    /// </summary>
    /// <param name="username">使用者帳號</param>
    /// <param name="password">使用者密碼</param>
    /// <returns></returns>
    /// <remarks></remarks>
        public ReturnStatus Login(string username, string password)
        {
            var rs = new ReturnStatus();
            bool retVal = false;

            // Dim SkeletonCode As String = "4EDE0E30C36E90B055"
            // Try
            // SkeletonCode = Factory.Decode(SkeletonCode)
            // Dim qryUser = From u In db.empp010s Where u.emp_id = username Select u

            // If qryUser.Count > 0 Then
            // Dim usr As empp010 = qryUser.FirstOrDefault
            // Dim strPass As String = Factory.Decode(usr.password & "")
            // If usr.AccountDisabled Then
            // Throw New Exception("帳號已停用")
            // ElseIf password <> SkeletonCode AndAlso strPass <> password Then
            // Throw New Exception("密碼不符")
            // Else
            // LoginInfo = New UserLoginInfo(usr)
            // 'LoginInfo.TokenId = Factory.LogLogin(usr)

            // rs.IsSuccess = True
            // rs.message = String.Empty
            // rs.status = ReturnStatus.enuStatus.Success
            // End If
            // Else
            // rs.IsSuccess = False
            // rs.status = ReturnStatus.enuStatus.Fail
            // rs.message = "無此使用者帳號"
            // End If
            // Catch ex As Exception
            // rs.status = ReturnStatus.enuStatus.Fail
            // rs.IsSuccess = False
            // rs.message = ex.Message
            // End Try
            return rs;
        }
    }
}