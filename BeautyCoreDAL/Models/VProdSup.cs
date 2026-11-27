using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class VProdSup
{
    public string ProdNo { get; set; } = null!;

    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public string? ProdUnit { get; set; }

    public string CreateId { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? SupNo { get; set; }

    public string? SupProdNo { get; set; }

    public double? SupPrice { get; set; }

    public string? Comment { get; set; }
}
