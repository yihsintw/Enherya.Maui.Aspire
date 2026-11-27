using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class InvCoordExpired
{
    public Guid Pkey { get; set; }

    public int PkeyItem { get; set; }

    public int Yr { get; set; }

    public int Mon { get; set; }

    public string ProdNo { get; set; } = null!;

    public string? ProdName { get; set; }

    public int? Qty { get; set; }

    public string? Comment { get; set; }
}
