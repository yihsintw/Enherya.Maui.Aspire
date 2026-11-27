using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysSaleType
{
    public string SaleType { get; set; } = null!;

    public string? TypeName { get; set; }

    public int? ItemNo { get; set; }
}
