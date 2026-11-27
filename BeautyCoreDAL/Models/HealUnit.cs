using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class HealUnit
{
    public Guid PkeyUnit { get; set; }

    public string Unit { get; set; } = null!;

    public bool IsDecimal { get; set; }
}
