using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SecApp
{
    public string AppCode { get; set; } = null!;

    public string? AppName { get; set; }

    public string? AppGroup { get; set; }

    public int? Item { get; set; }

    public int? SubItem { get; set; }

    public int SubSort { get; set; }

    public bool IsMenu { get; set; }

    public int Lvl { get; set; }

    public string? ParentCode { get; set; }

    public bool Disabled { get; set; }

    public bool DeviceLimited { get; set; }

    public virtual ICollection<SecPositionsApp> SecPositionsApps { get; set; } = new List<SecPositionsApp>();

    public virtual ICollection<SecUsersApp> SecUsersApps { get; set; } = new List<SecUsersApp>();
}
