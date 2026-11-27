using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysAppPermission
{
    public string AppId { get; set; } = null!;

    public string? AppName { get; set; }

    public int PriorityId { get; set; }

    public bool IsEnabled { get; set; }
}
