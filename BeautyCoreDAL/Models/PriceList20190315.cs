using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class PriceList20190315
{
    public string? ProdType { get; set; }

    public string? ProdNo { get; set; }

    public string? PordName { get; set; }

    public double? OriginalSale { get; set; }

    public double? AdjustedSale { get; set; }

    public double? OriginalBase { get; set; }

    public double? AdjustedBase { get; set; }
}
