using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class VCommSaleitemPerc
{
    public string ItemType { get; set; } = null!;

    public int? PositionId { get; set; }

    public string? HealItemNo { get; set; }

    public Guid? PkeySubCat { get; set; }

    public double? Perc { get; set; }
}
