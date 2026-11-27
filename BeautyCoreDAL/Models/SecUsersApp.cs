using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SecUsersApp
{
    public Guid Pkey { get; set; }

    public string AppCode { get; set; } = null!;

    public string EmpId { get; set; } = null!;

    public bool EnableAccess { get; set; }

    public bool EnableInsert { get; set; }

    public bool EnableModify { get; set; }

    public bool EnableDelete { get; set; }

    public bool EnablePrint { get; set; }

    public bool? EnableViewall { get; set; }

    public virtual SecApp AppCodeNavigation { get; set; } = null!;

    public virtual Empp010 Emp { get; set; } = null!;
}
