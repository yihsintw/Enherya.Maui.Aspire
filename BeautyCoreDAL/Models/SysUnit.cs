using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysUnit
{
    public Guid PkeyUnit { get; set; }

    public string Unit { get; set; } = null!;
}
