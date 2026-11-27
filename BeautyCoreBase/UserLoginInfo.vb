Imports BeautyCoreDAL.Models

Public Class UserLoginInfo

    Public IsLogin As Boolean = False
    Public Property IsSuccess As Boolean = False
    Public Property Message As String

    Private _enable_access As Boolean

    Public Property enable_access() As Boolean
        Get
            Return _enable_access
        End Get
        Set(ByVal value As Boolean)
            _enable_access = value
        End Set
    End Property

    Public Property eligible_device As Boolean

    Private _enable_insert As Boolean
    Public Property enable_insert() As Boolean
        Get
            Return _enable_insert
        End Get
        Set(ByVal value As Boolean)
            _enable_insert = value
        End Set
    End Property

    Private _enable_modify As Boolean
    Public Property enable_modify() As Boolean
        Get
            Return _enable_modify
        End Get
        Set(ByVal value As Boolean)
            _enable_modify = value
        End Set
    End Property

    Private _enable_delete As Boolean
    Public Property enable_delete() As Boolean
        Get
            Return _enable_delete
        End Get
        Set(ByVal value As Boolean)
            _enable_delete = value
        End Set
    End Property

    Private _enable_print As Boolean
    Public Property enable_print() As Boolean
        Get
            Return _enable_print
        End Get
        Set(ByVal value As Boolean)
            _enable_print = value
        End Set
    End Property

    Public Property enable_viewall As Boolean
    Private _allow_access_admin_tool As Boolean
    ''' <summary>
    ''' 是否允許進入管理系統, 只是等級0/1的使用者可以進入管理介面
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property allow_access_admin_tool() As Boolean
        Get
            Return _allow_access_admin_tool
        End Get
        Set(ByVal value As Boolean)
            _allow_access_admin_tool = value
        End Set
    End Property


    Private _allow_write As Boolean
    ''' <summary>
    ''' 是否允許修改資料
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property allow_write() As Boolean
        Get
            Return _allow_write
        End Get
        Set(ByVal value As Boolean)
            _allow_write = value
        End Set
    End Property

    Private _allow_read As Boolean
    ''' <summary>
    ''' 是否允許讀取資料
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property allow_read() As Boolean
        Get
            Return _allow_read
        End Get
        Set(ByVal value As Boolean)
            _allow_read = value
        End Set
    End Property

    Private _positions As List(Of SecPosition)
    ''' <summary>
    ''' 取得職稱集合
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Positions() As List(Of SecPosition)
        Get
            Return _positions
        End Get
        Set(ByVal value As List(Of SecPosition))
            _positions = value
        End Set
    End Property


    Private _priority_id As Integer
    Public Property priority_id() As Integer
        Get
            Return _priority_id
        End Get
        Set(ByVal value As Integer)
            _priority_id = value
        End Set
    End Property

    Private _priority_name As String
    Public Property priority_name() As String
        Get
            Return _priority_name
        End Get
        Set(ByVal value As String)
            _priority_name = value
        End Set
    End Property

    Private _empname As String
    Public Property emp_name() As String
        Get
            Return _empname
        End Get
        Set(ByVal value As String)
            _empname = value
        End Set
    End Property

    Private _emp_id As String
    Public Property emp_id() As String
        Get
            Return _emp_id
        End Get
        Set(ByVal value As String)
            _emp_id = value
        End Set
    End Property

    Private _TokenId As Guid?
    Public Property TokenId() As Guid?
        Get
            Return _TokenId
        End Get
        Set(ByVal value As Guid?)
            _TokenId = value
        End Set
    End Property

    Public Property TemporaryUse As Boolean = False

    Public Function current_password() As String
        Dim retVal As String = ""
        'Dim usr = db.Empp010s.Where(Function(p) p.EmpId = emp_id).FirstOrDefault
        'If usr IsNot Nothing Then
        '    ' retVal = Factory.Decode(usr.password)
        'Else
        '    retVal = ""
        'End If
        Return retVal
    End Function

    Public Shared db As ClinicContext = Nothing
    Sub New(ByVal usr As Empp010)

        ListObject = usr
        emp_id = usr.EmpId
        emp_name = usr.EmpName
        email = usr.Email
        TemporaryUse = usr.TemporaryUse

        If usr.PriorityId.HasValue Then
            priority_id = usr.PriorityId
        End If

        Dim qryP = db.SecPriorityLevels.Where(Function(f) f.PriorityId = priority_id).FirstOrDefault
        If qryP IsNot Nothing Then
            With qryP
                priority_name = .PriorityName

                If .AllowAccessAdmin.HasValue Then


                    allow_access_admin_tool = .AllowAccessAdmin
                End If
                If .AllowRead.HasValue Then
                    allow_read = .AllowRead
                End If
                If .AllowWrite.HasValue Then
                    allow_write = .AllowWrite
                End If
            End With
        End If


        _positions = New List(Of SecPosition)


        Dim qryPos = db.SecEmpInPositions.Where(Function(f) f.EmpId = emp_id).ToList()

        If qryPos.Count > 0 Then
            For Each pos In qryPos
                Dim positionId = pos.PositionId
                Dim p = db.SecPositions.FirstOrDefault(Function(f) f.PositionId = positionId)
                If p IsNot Nothing Then
                    _positions.Add(p)
                    '_positions.Add(New SecPosition With {.PositionId = positionId, .Position = p.Position})
                End If
                '_positions.Add(New SecPosition With {.PositionId = db.SecPositions.FirstOrDefault(Function(f) f.PositionId = positionId).PositionId})
            Next
        End If
    End Sub

    Public ListObject As Empp010

    Sub New()

    End Sub

    'Function ValidatePermission(ByVal app_code As String, Optional skipAdminRight As Boolean = False) As PermissionInfo
    '    Dim permInfo As New PermissionInfo
    '    Dim deviceLimited As Boolean = False
    '    Dim eligibleDevice As Boolean = True
    '    Dim qry = db.sec_apps.FirstOrDefault(Function(p) p.app_code = app_code)
    '    If qry IsNot Nothing Then
    '        deviceLimited = qry.DeviceLimited
    '    End If
    '    '有設備權限限制
    '    If deviceLimited Then
    '        eligibleDevice = False
    '        'Dim deviceName As String = Trim(My.Computer.Name & "").ToUpper()
    '        ''如果在權限清單裡面
    '        'If db.sec_devices_apps.Where(Function(p) p.AppCode = app_code AndAlso p.DeviceName = deviceName).Any Then
    '        '    eligibleDevice = True
    '        'End If
    '    End If
    '    permInfo.EligibleDevice = eligibleDevice
    '    If eligibleDevice Then
    '        If Not skipAdminRight AndAlso HasPosition("系統管理員") Then
    '            permInfo.enable_access = True
    '            permInfo.enable_modify = True
    '            permInfo.enable_delete = True
    '            permInfo.enable_insert = True
    '            permInfo.enable_print = True
    '            permInfo.enable_viewall = True
    '        Else
    '            Using db As New BeautyDAL.BeautyDataClassesDataContext(Factory.ConnStr)
    '                Dim posList = db.sec_positions_apps.Where(Function(p) p.app_code = app_code).ToList
    '                Dim EmpList = db.sec_users_apps.Where(Function(p) p.app_code = app_code).ToList

    '                'Dim position_id As Integer
    '                Dim positionIDs = Positions.Select(Function(p) p.position_id).ToList
    '                Dim permPLst = EmpList.Where(Function(p) p.emp_id = Me.emp_id).ToList
    '                Dim permLst = posList.Where(Function(p) positionIDs.Contains(p.position_id))
    '                If permPLst.Count > 0 Then
    '                    If permPLst.Where(Function(p) p.enable_access = True).Count > 0 Then
    '                        permInfo.enable_access = True
    '                    Else
    '                        permInfo.enable_access = False
    '                    End If

    '                    If permPLst.Where(Function(p) p.enable_insert = True).Count > 0 Then
    '                        permInfo.enable_insert = True
    '                    Else
    '                        permInfo.enable_insert = False
    '                    End If

    '                    If permPLst.Where(Function(p) p.enable_modify = True).Count > 0 Then
    '                        permInfo.enable_modify = True
    '                    Else
    '                        permInfo.enable_modify = False
    '                    End If

    '                    If permPLst.Where(Function(p) p.enable_delete = True).Count > 0 Then
    '                        permInfo.enable_delete = True
    '                    Else
    '                        permInfo.enable_delete = False
    '                    End If

    '                    If permPLst.Where(Function(p) p.enable_print = True).Count > 0 Then
    '                        permInfo.enable_print = True
    '                    Else
    '                        permInfo.enable_print = False
    '                    End If

    '                    If permPLst.Where(Function(p) p.enable_viewall.HasValue AndAlso p.enable_viewall = True).Count > 0 Then
    '                        permInfo.enable_viewall = True
    '                    Else
    '                        permInfo.enable_viewall = False
    '                    End If
    '                ElseIf permLst.Count > 0 Then
    '                    If permLst.Where(Function(p) p.enable_access.HasValue AndAlso p.enable_access = True).Count > 0 Then
    '                        permInfo.enable_access = True
    '                    Else
    '                        permInfo.enable_access = False
    '                    End If

    '                    If permLst.Where(Function(p) p.enable_insert.HasValue AndAlso p.enable_insert = True).Count > 0 Then
    '                        permInfo.enable_insert = True
    '                    Else
    '                        permInfo.enable_insert = False
    '                    End If

    '                    If permLst.Where(Function(p) p.enable_modify.HasValue AndAlso p.enable_modify = True).Count > 0 Then
    '                        permInfo.enable_modify = True
    '                    Else
    '                        permInfo.enable_modify = False
    '                    End If

    '                    If permLst.Where(Function(p) p.enable_delete.HasValue AndAlso p.enable_delete = True).Count > 0 Then
    '                        permInfo.enable_delete = True
    '                    Else
    '                        permInfo.enable_delete = False
    '                    End If

    '                    If permLst.Where(Function(p) p.enable_print.HasValue AndAlso p.enable_print = True).Count > 0 Then
    '                        permInfo.enable_print = True
    '                    Else
    '                        permInfo.enable_print = False
    '                    End If

    '                    If permLst.Where(Function(p) p.enable_viewall.HasValue AndAlso p.enable_viewall = True).Count > 0 Then
    '                        permInfo.enable_viewall = True
    '                    Else
    '                        permInfo.enable_viewall = False
    '                    End If
    '                Else
    '                    permInfo.enable_access = False
    '                    permInfo.enable_modify = False
    '                    permInfo.enable_delete = False
    '                    permInfo.enable_insert = False
    '                    permInfo.enable_print = False
    '                    permInfo.enable_viewall = False
    '                End If

    '            End Using
    '        End If
    '    Else
    '        permInfo.enable_access = False
    '        permInfo.enable_modify = False
    '        permInfo.enable_delete = False
    '        permInfo.enable_insert = False
    '        permInfo.enable_print = False
    '        permInfo.enable_viewall = False
    '    End If

    '    enable_access = permInfo.enable_access
    '    enable_modify = permInfo.enable_modify
    '    enable_delete = permInfo.enable_delete
    '    enable_insert = permInfo.enable_insert
    '    enable_print = permInfo.enable_print
    '    enable_viewall = permInfo.enable_viewall
    '    eligible_device = permInfo.EligibleDevice

    '    Return permInfo
    'End Function

    'Public Shared Function ValidatePermission(userId As String, ByVal app_code As String) As PermissionInfo
    '    Dim permInfo As New PermissionInfo
    '    Dim usr As New CurrentUser()

    '    If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
    '        permInfo.enable_access = True
    '        permInfo.enable_modify = True
    '        permInfo.enable_delete = True
    '        permInfo.enable_insert = True
    '        permInfo.enable_print = True
    '    Else
    '        Using db As New BeautyDAL.BeautyDataClassesDataContext(Factory.ConnStr)
    '            Dim posList = db.sec_positions_apps.Where(Function(p) p.app_code = app_code).ToList
    '            Dim EmpList = db.sec_users_apps.Where(Function(p) p.app_code = app_code).ToList

    '            'Dim position_id As Integer
    '            Dim positionIDs = Positions.Select(Function(p) p.position_id).ToList
    '            Dim permPLst = EmpList.Where(Function(p) p.emp_id = Me.emp_id).ToList
    '            Dim permLst = posList.Where(Function(p) positionIDs.Contains(p.position_id))
    '            If permPLst.Count > 0 Then
    '                If permPLst.Where(Function(p) p.enable_access = True).Count > 0 Then
    '                    permInfo.enable_access = True
    '                Else
    '                    permInfo.enable_access = False
    '                End If

    '                If permPLst.Where(Function(p) p.enable_insert = True).Count > 0 Then
    '                    permInfo.enable_insert = True
    '                Else
    '                    permInfo.enable_insert = False
    '                End If

    '                If permPLst.Where(Function(p) p.enable_modify = True).Count > 0 Then
    '                    permInfo.enable_modify = True
    '                Else
    '                    permInfo.enable_modify = False
    '                End If

    '                If permPLst.Where(Function(p) p.enable_delete = True).Count > 0 Then
    '                    permInfo.enable_delete = True
    '                Else
    '                    permInfo.enable_delete = False
    '                End If

    '                If permPLst.Where(Function(p) p.enable_print = True).Count > 0 Then
    '                    permInfo.enable_print = True
    '                Else
    '                    permInfo.enable_print = False
    '                End If
    '            ElseIf permLst.Count > 0 Then
    '                If permLst.Where(Function(p) p.enable_access.HasValue AndAlso p.enable_access = True).Count > 0 Then
    '                    permInfo.enable_access = True
    '                Else
    '                    permInfo.enable_access = False
    '                End If

    '                If permLst.Where(Function(p) p.enable_insert.HasValue AndAlso p.enable_insert = True).Count > 0 Then
    '                    permInfo.enable_insert = True
    '                Else
    '                    permInfo.enable_insert = False
    '                End If

    '                If permLst.Where(Function(p) p.enable_modify.HasValue AndAlso p.enable_modify = True).Count > 0 Then
    '                    permInfo.enable_modify = True
    '                Else
    '                    permInfo.enable_modify = False
    '                End If

    '                If permLst.Where(Function(p) p.enable_delete.HasValue AndAlso p.enable_delete = True).Count > 0 Then
    '                    permInfo.enable_delete = True
    '                Else
    '                    permInfo.enable_delete = False
    '                End If

    '                If permLst.Where(Function(p) p.enable_print.HasValue AndAlso p.enable_print = True).Count > 0 Then
    '                    permInfo.enable_print = True
    '                Else
    '                    permInfo.enable_print = False
    '                End If
    '            Else
    '                permInfo.enable_access = False
    '                permInfo.enable_modify = False
    '                permInfo.enable_delete = False
    '                permInfo.enable_insert = False
    '                permInfo.enable_print = False
    '            End If

    '        End Using
    '    End If
    '    enable_access = permInfo.enable_access
    '    enable_modify = permInfo.enable_modify
    '    enable_delete = permInfo.enable_delete
    '    enable_insert = permInfo.enable_insert
    '    enable_print = permInfo.enable_print

    '    Return permInfo
    'End Function

    Function ChangePassword(ByVal newPass As String) As ReturnStatus
        Dim rs As New ReturnStatus
        Try
            'Dim usr = db.Empp010s.Where(Function(p) p.EmpId = emp_id).FirstOrDefault
            'If usr IsNot Nothing Then
            '    'usr.password = Factory.Encrypt(newPass)
            '    'db.SubmitChanges()
            'End If
            'rs.IsSuccess = True
        Catch ex As Exception
            rs.IsSuccess = False
            rs.message = ex.Message
        End Try
        Return rs
    End Function

    Function HasPosition(pos As String) As Boolean
        Dim retVal As Boolean = False
        'retVal = Positions.Where(Function(p) p.position.Contains(pos)).Any
        Return retVal
    End Function

    Private _Email As String
    Public Property email() As String
        Get
            Return _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property
End Class
