using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ProdSup
{
    public Guid Pkey { get; set; }

    public string? ProdNo { get; set; }

    public string? SupNo { get; set; }

    public string? SupProdNo { get; set; }

    public double? SupPrice { get; set; }

    public string? Comment { get; set; }

    public string CreateId { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? UpdateId { get; set; }

    public DateTime? UpdateDate { get; set; }
}
