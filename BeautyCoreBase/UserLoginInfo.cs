using System;
using System.Collections.Generic;
using System.Linq;
using BeautyCoreDAL.Models;

namespace BeautyCoreBase
{

    public class UserLoginInfo
    {

        public bool IsLogin = false;
        public bool IsSuccess { get; set; } = false;
        public string Message { get; set; }

        private bool _enable_access;

        public bool enable_access
        {
            get
            {
                return _enable_access;
            }
            set
            {
                _enable_access = value;
            }
        }

        public bool eligible_device { get; set; }

        private bool _enable_insert;
        public bool enable_insert
        {
            get
            {
                return _enable_insert;
            }
            set
            {
                _enable_insert = value;
            }
        }

        private bool _enable_modify;
        public bool enable_modify
        {
            get
            {
                return _enable_modify;
            }
            set
            {
                _enable_modify = value;
            }
        }

        private bool _enable_delete;
        public bool enable_delete
        {
            get
            {
                return _enable_delete;
            }
            set
            {
                _enable_delete = value;
            }
        }

        private bool _enable_print;
        public bool enable_print
        {
            get
            {
                return _enable_print;
            }
            set
            {
                _enable_print = value;
            }
        }

        public bool enable_viewall { get; set; }
        private bool _allow_access_admin_tool;
        /// <summary>
    /// 是否允許進入管理系統, 只是等級0/1的使用者可以進入管理介面
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
        public bool allow_access_admin_tool
        {
            get
            {
                return _allow_access_admin_tool;
            }
            set
            {
                _allow_access_admin_tool = value;
            }
        }


        private bool _allow_write;
        /// <summary>
    /// 是否允許修改資料
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
        public bool allow_write
        {
            get
            {
                return _allow_write;
            }
            set
            {
                _allow_write = value;
            }
        }

        private bool _allow_read;
        /// <summary>
    /// 是否允許讀取資料
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
        public bool allow_read
        {
            get
            {
                return _allow_read;
            }
            set
            {
                _allow_read = value;
            }
        }

        private List<SecPosition> _positions;
        /// <summary>
    /// 取得職稱集合
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
        public List<SecPosition> Positions
        {
            get
            {
                return _positions;
            }
            set
            {
                _positions = value;
            }
        }


        private int _priority_id;
        public int priority_id
        {
            get
            {
                return _priority_id;
            }
            set
            {
                _priority_id = value;
            }
        }

        private string _priority_name;
        public string priority_name
        {
            get
            {
                return _priority_name;
            }
            set
            {
                _priority_name = value;
            }
        }

        private string _empname;
        public string emp_name
        {
            get
            {
                return _empname;
            }
            set
            {
                _empname = value;
            }
        }

        private string _emp_id;
        public string emp_id
        {
            get
            {
                return _emp_id;
            }
            set
            {
                _emp_id = value;
            }
        }

        private Guid? _TokenId;
        public Guid? TokenId
        {
            get
            {
                return _TokenId;
            }
            set
            {
                _TokenId = value;
            }
        }

        public bool TemporaryUse { get; set; } = false;

        public string current_password()
        {
            string retVal = "";
            // Dim usr = db.Empp010s.Where(Function(p) p.EmpId = emp_id).FirstOrDefault
            // If usr IsNot Nothing Then
            // ' retVal = Factory.Decode(usr.password)
            // Else
            // retVal = ""
            // End If
            return retVal;
        }

        public static ClinicContext db = null;
        public UserLoginInfo(Empp010 usr)
        {

            ListObject = usr;
            emp_id = usr.EmpId;
            emp_name = usr.EmpName;
            email = usr.Email;
            TemporaryUse = usr.TemporaryUse;

            if (usr.PriorityId.HasValue)
            {
                priority_id = (int)usr.PriorityId;
            }

            var qryP = db.SecPriorityLevels.Where(f => f.PriorityId == priority_id).FirstOrDefault();
            if (qryP is not null)
            {
                priority_name = qryP.PriorityName;

                if (qryP.AllowAccessAdmin.HasValue)
                {


                    allow_access_admin_tool = (bool)qryP.AllowAccessAdmin;
                }
                if (qryP.AllowRead.HasValue)
                {
                    allow_read = (bool)qryP.AllowRead;
                }
                if (qryP.AllowWrite.HasValue)
                {
                    allow_write = (bool)qryP.AllowWrite;
                }
            }


            _positions = new List<SecPosition>();


            var qryPos = db.SecEmpInPositions.Where(f => f.EmpId == emp_id).ToList();

            if (qryPos.Count > 0)
            {
                foreach (var pos in qryPos)
                {
                    int positionId = pos.PositionId;
                    var p = db.SecPositions.FirstOrDefault(f => f.PositionId == positionId);
                    if (p is not null)
                    {
                        _positions.Add(p);
                        // _positions.Add(New SecPosition With {.PositionId = positionId, .Position = p.Position})
                    }
                    // _positions.Add(New SecPosition With {.PositionId = db.SecPositions.FirstOrDefault(Function(f) f.PositionId = positionId).PositionId})
                }
            }
        }

        public Empp010 ListObject;

        public UserLoginInfo()
        {

        }

        // Function ValidatePermission(ByVal app_code As String, Optional skipAdminRight As Boolean = False) As PermissionInfo
        // Dim permInfo As New PermissionInfo
        // Dim deviceLimited As Boolean = False
        // Dim eligibleDevice As Boolean = True
        // Dim qry = db.sec_apps.FirstOrDefault(Function(p) p.app_code = app_code)
        // If qry IsNot Nothing Then
        // deviceLimited = qry.DeviceLimited
        // End If
        // '有設備權限限制
        // If deviceLimited Then
        // eligibleDevice = False
        // 'Dim deviceName As String = Trim(My.Computer.Name & "").ToUpper()
        // ''如果在權限清單裡面
        // 'If db.sec_devices_apps.Where(Function(p) p.AppCode = app_code AndAlso p.DeviceName = deviceName).Any Then
        // '    eligibleDevice = True
        // 'End If
        // End If
        // permInfo.EligibleDevice = eligibleDevice
        // If eligibleDevice Then
        // If Not skipAdminRight AndAlso HasPosition("系統管理員") Then
        // permInfo.enable_access = True
        // permInfo.enable_modify = True
        // permInfo.enable_delete = True
        // permInfo.enable_insert = True
        // permInfo.enable_print = True
        // permInfo.enable_viewall = True
        // Else
        // Using db As New BeautyDAL.BeautyDataClassesDataContext(Factory.ConnStr)
        // Dim posList = db.sec_positions_apps.Where(Function(p) p.app_code = app_code).ToList
        // Dim EmpList = db.sec_users_apps.Where(Function(p) p.app_code = app_code).ToList

        // 'Dim position_id As Integer
        // Dim positionIDs = Positions.Select(Function(p) p.position_id).ToList
        // Dim permPLst = EmpList.Where(Function(p) p.emp_id = Me.emp_id).ToList
        // Dim permLst = posList.Where(Function(p) positionIDs.Contains(p.position_id))
        // If permPLst.Count > 0 Then
        // If permPLst.Where(Function(p) p.enable_access = True).Count > 0 Then
        // permInfo.enable_access = True
        // Else
        // permInfo.enable_access = False
        // End If

        // If permPLst.Where(Function(p) p.enable_insert = True).Count > 0 Then
        // permInfo.enable_insert = True
        // Else
        // permInfo.enable_insert = False
        // End If

        // If permPLst.Where(Function(p) p.enable_modify = True).Count > 0 Then
        // permInfo.enable_modify = True
        // Else
        // permInfo.enable_modify = False
        // End If

        // If permPLst.Where(Function(p) p.enable_delete = True).Count > 0 Then
        // permInfo.enable_delete = True
        // Else
        // permInfo.enable_delete = False
        // End If

        // If permPLst.Where(Function(p) p.enable_print = True).Count > 0 Then
        // permInfo.enable_print = True
        // Else
        // permInfo.enable_print = False
        // End If

        // If permPLst.Where(Function(p) p.enable_viewall.HasValue AndAlso p.enable_viewall = True).Count > 0 Then
        // permInfo.enable_viewall = True
        // Else
        // permInfo.enable_viewall = False
        // End If
        // ElseIf permLst.Count > 0 Then
        // If permLst.Where(Function(p) p.enable_access.HasValue AndAlso p.enable_access = True).Count > 0 Then
        // permInfo.enable_access = True
        // Else
        // permInfo.enable_access = False
        // End If

        // If permLst.Where(Function(p) p.enable_insert.HasValue AndAlso p.enable_insert = True).Count > 0 Then
        // permInfo.enable_insert = True
        // Else
        // permInfo.enable_insert = False
        // End If

        // If permLst.Where(Function(p) p.enable_modify.HasValue AndAlso p.enable_modify = True).Count > 0 Then
        // permInfo.enable_modify = True
        // Else
        // permInfo.enable_modify = False
        // End If

        // If permLst.Where(Function(p) p.enable_delete.HasValue AndAlso p.enable_delete = True).Count > 0 Then
        // permInfo.enable_delete = True
        // Else
        // permInfo.enable_delete = False
        // End If

        // If permLst.Where(Function(p) p.enable_print.HasValue AndAlso p.enable_print = True).Count > 0 Then
        // permInfo.enable_print = True
        // Else
        // permInfo.enable_print = False
        // End If

        // If permLst.Where(Function(p) p.enable_viewall.HasValue AndAlso p.enable_viewall = True).Count > 0 Then
        // permInfo.enable_viewall = True
        // Else
        // permInfo.enable_viewall = False
        // End If
        // Else
        // permInfo.enable_access = False
        // permInfo.enable_modify = False
        // permInfo.enable_delete = False
        // permInfo.enable_insert = False
        // permInfo.enable_print = False
        // permInfo.enable_viewall = False
        // End If

        // End Using
        // End If
        // Else
        // permInfo.enable_access = False
        // permInfo.enable_modify = False
        // permInfo.enable_delete = False
        // permInfo.enable_insert = False
        // permInfo.enable_print = False
        // permInfo.enable_viewall = False
        // End If

        // enable_access = permInfo.enable_access
        // enable_modify = permInfo.enable_modify
        // enable_delete = permInfo.enable_delete
        // enable_insert = permInfo.enable_insert
        // enable_print = permInfo.enable_print
        // enable_viewall = permInfo.enable_viewall
        // eligible_device = permInfo.EligibleDevice

        // Return permInfo
        // End Function

        // Public Shared Function ValidatePermission(userId As String, ByVal app_code As String) As PermissionInfo
        // Dim permInfo As New PermissionInfo
        // Dim usr As New CurrentUser()

        // If CurrentUser.instance.LoginInfo.HasPosition("系統管理員") Then
        // permInfo.enable_access = True
        // permInfo.enable_modify = True
        // permInfo.enable_delete = True
        // permInfo.enable_insert = True
        // permInfo.enable_print = True
        // Else
        // Using db As New BeautyDAL.BeautyDataClassesDataContext(Factory.ConnStr)
        // Dim posList = db.sec_positions_apps.Where(Function(p) p.app_code = app_code).ToList
        // Dim EmpList = db.sec_users_apps.Where(Function(p) p.app_code = app_code).ToList

        // 'Dim position_id As Integer
        // Dim positionIDs = Positions.Select(Function(p) p.position_id).ToList
        // Dim permPLst = EmpList.Where(Function(p) p.emp_id = Me.emp_id).ToList
        // Dim permLst = posList.Where(Function(p) positionIDs.Contains(p.position_id))
        // If permPLst.Count > 0 Then
        // If permPLst.Where(Function(p) p.enable_access = True).Count > 0 Then
        // permInfo.enable_access = True
        // Else
        // permInfo.enable_access = False
        // End If

        // If permPLst.Where(Function(p) p.enable_insert = True).Count > 0 Then
        // permInfo.enable_insert = True
        // Else
        // permInfo.enable_insert = False
        // End If

        // If permPLst.Where(Function(p) p.enable_modify = True).Count > 0 Then
        // permInfo.enable_modify = True
        // Else
        // permInfo.enable_modify = False
        // End If

        // If permPLst.Where(Function(p) p.enable_delete = True).Count > 0 Then
        // permInfo.enable_delete = True
        // Else
        // permInfo.enable_delete = False
        // End If

        // If permPLst.Where(Function(p) p.enable_print = True).Count > 0 Then
        // permInfo.enable_print = True
        // Else
        // permInfo.enable_print = False
        // End If
        // ElseIf permLst.Count > 0 Then
        // If permLst.Where(Function(p) p.enable_access.HasValue AndAlso p.enable_access = True).Count > 0 Then
        // permInfo.enable_access = True
        // Else
        // permInfo.enable_access = False
        // End If

        // If permLst.Where(Function(p) p.enable_insert.HasValue AndAlso p.enable_insert = True).Count > 0 Then
        // permInfo.enable_insert = True
        // Else
        // permInfo.enable_insert = False
        // End If

        // If permLst.Where(Function(p) p.enable_modify.HasValue AndAlso p.enable_modify = True).Count > 0 Then
        // permInfo.enable_modify = True
        // Else
        // permInfo.enable_modify = False
        // End If

        // If permLst.Where(Function(p) p.enable_delete.HasValue AndAlso p.enable_delete = True).Count > 0 Then
        // permInfo.enable_delete = True
        // Else
        // permInfo.enable_delete = False
        // End If

        // If permLst.Where(Function(p) p.enable_print.HasValue AndAlso p.enable_print = True).Count > 0 Then
        // permInfo.enable_print = True
        // Else
        // permInfo.enable_print = False
        // End If
        // Else
        // permInfo.enable_access = False
        // permInfo.enable_modify = False
        // permInfo.enable_delete = False
        // permInfo.enable_insert = False
        // permInfo.enable_print = False
        // End If

        // End Using
        // End If
        // enable_access = permInfo.enable_access
        // enable_modify = permInfo.enable_modify
        // enable_delete = permInfo.enable_delete
        // enable_insert = permInfo.enable_insert
        // enable_print = permInfo.enable_print

        // Return permInfo
        // End Function

        public ReturnStatus ChangePassword(string newPass)
        {
            var rs = new ReturnStatus();
            try
            {
            }
            // Dim usr = db.Empp010s.Where(Function(p) p.EmpId = emp_id).FirstOrDefault
            // If usr IsNot Nothing Then
            // 'usr.password = Factory.Encrypt(newPass)
            // 'db.SubmitChanges()
            // End If
            // rs.IsSuccess = True
            catch (Exception ex)
            {
                rs.IsSuccess = false;
                rs.message = ex.Message;
            }
            return rs;
        }

        public bool HasPosition(string pos)
        {
            bool retVal = false;
            // retVal = Positions.Where(Function(p) p.position.Contains(pos)).Any
            return retVal;
        }

        private string _Email;
        public string email
        {
            get
            {
                return _Email;
            }
            set
            {
                _Email = value;
            }
        }
    }
}