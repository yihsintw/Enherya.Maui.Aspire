using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommConfig
{
    public Guid Pkey { get; set; }

    public string? CommType { get; set; }

    public int? PositionId { get; set; }

    public double? Perc1 { get; set; }

    public double? Perc2 { get; set; }

    public double? Amount { get; set; }
}
