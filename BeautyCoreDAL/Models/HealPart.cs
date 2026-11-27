using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class HealPart
{
    public string HealPartNo { get; set; } = null!;

    public string? ItemName { get; set; }

    public bool IsDeleted { get; set; }
}
