using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Rec010ItemExpired
{
    public Guid Pkey { get; set; }

    public Guid PkeyRecItem { get; set; }

    public int Yr { get; set; }

    public int Mon { get; set; }

    public string? ProdNo { get; set; }

    public string? ProdName { get; set; }

    public string Qty { get; set; } = null!;
}
