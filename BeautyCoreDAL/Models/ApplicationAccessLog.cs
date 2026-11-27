using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ApplicationAccessLog
{
    public int SysId { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public string? AppCode { get; set; }

    public string? AppName { get; set; }

    public string? AccessStatus { get; set; }

    public DateTime? AccessDateTime { get; set; }

    public string? MachineName { get; set; }

    public string? MachineIp { get; set; }

    public string? PermissionType { get; set; }

    public string? Comment { get; set; }
}
