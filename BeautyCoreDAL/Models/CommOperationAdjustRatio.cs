using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommOperationAdjustRatio
{
    public Guid Pkey { get; set; }

    public int? Yr { get; set; }

    public int? Mon { get; set; }

    public double? RatioA { get; set; }

    public double? RatioB { get; set; }

    public string? CreateName { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UpdateName { get; set; }

    public DateTime? UpdateDate { get; set; }
}
