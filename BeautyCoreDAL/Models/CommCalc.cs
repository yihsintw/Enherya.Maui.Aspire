using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommCalc
{
    public Guid Pkey { get; set; }

    public int? PositionId { get; set; }

    public int? Ctype { get; set; }

    public int? MinSale { get; set; }

    public int? Pct { get; set; }
}
