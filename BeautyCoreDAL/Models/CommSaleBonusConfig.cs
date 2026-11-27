using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommSaleBonusConfig
{
    public Guid Pkey { get; set; }

    public int? PositionId { get; set; }

    public int? FloorAmount { get; set; }

    public int? CeilAmount { get; set; }

    public double? Perc { get; set; }

    public string? Btype { get; set; }
}
