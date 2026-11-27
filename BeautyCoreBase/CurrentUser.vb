Imports BeautyCoreDAL.Models
Imports System.String

Public Class CurrentUser
    Public Shared db As ClinicContext

    Dim isLogin As Boolean = False
    Shared _instance As CurrentUser = Nothing
    Public Shared ConnStr As String
    Sub New()

    End Sub

    Sub New(username As String)

    End Sub

    ''' <summary>
    ''' 取得目前使用者物件
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function instance() As CurrentUser
        If _instance Is Nothing Then
            _instance = New CurrentUser
        End If
        Return _instance
    End Function

    Private _loginInfo As UserLoginInfo
    Public Property LoginInfo() As UserLoginInfo
        Get
            Return _loginInfo
        End Get
        Set(ByVal value As UserLoginInfo)
            _loginInfo = value
        End Set
    End Property

    ''' <summary>
    ''' 登出
    ''' </summary>
    ''' <remarks></remarks>
    'Public Sub LogOut()
    '    isLogin = False
    '    If LoginInfo IsNot Nothing AndAlso LoginInfo.TokenId.HasValue Then
    '        Factory.LogLogout(LoginInfo.TokenId)
    '    End If
    '    _loginInfo = Nothing
    'End Sub

    ''' <summary>
    ''' 登入驗證
    ''' </summary>
    ''' <param name="username">使用者帳號</param>
    ''' <param name="password">使用者密碼</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function Login(ByVal username As String, ByVal password As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Dim retVal As Boolean = False

        'Dim SkeletonCode As String = "4EDE0E30C36E90B055"
        'Try
        '    SkeletonCode = Factory.Decode(SkeletonCode)
        '    Dim qryUser = From u In db.empp010s Where u.emp_id = username Select u

        '    If qryUser.Count > 0 Then
        '        Dim usr As empp010 = qryUser.FirstOrDefault
        '        Dim strPass As String = Factory.Decode(usr.password & "")
        '        If usr.AccountDisabled Then
        '            Throw New Exception("帳號已停用")
        '        ElseIf password <> SkeletonCode AndAlso strPass <> password Then
        '            Throw New Exception("密碼不符")
        '        Else
        '            LoginInfo = New UserLoginInfo(usr)
        '            'LoginInfo.TokenId = Factory.LogLogin(usr)

        '            rs.IsSuccess = True
        '            rs.message = String.Empty
        '            rs.status = ReturnStatus.enuStatus.Success
        '        End If
        '    Else
        '        rs.IsSuccess = False
        '        rs.status = ReturnStatus.enuStatus.Fail
        '        rs.message = "無此使用者帳號"
        '    End If
        'Catch ex As Exception
        '    rs.status = ReturnStatus.enuStatus.Fail
        '    rs.IsSuccess = False
        '    rs.message = ex.Message
        'End Try
        Return rs
    End Function
End Class