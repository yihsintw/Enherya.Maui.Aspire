using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommSaleConfig
{
    public Guid Pkey { get; set; }

    public string? HealItemNo { get; set; }

    public int? FloorAmount { get; set; }

    public int? CeilAmount { get; set; }

    public double? Perc { get; set; }

    public int? PositionId { get; set; }

    public Guid? PkeySubCat { get; set; }
}
