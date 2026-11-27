using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysLogLogin
{
    public Guid Pkey { get; set; }

    public string UserId { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public DateTime? LoginTime { get; set; }

    public DateTime? LogoutTime { get; set; }

    public string? AppVersion { get; set; }

    public string? Ipadress { get; set; }

    public string? ComputerName { get; set; }
}
