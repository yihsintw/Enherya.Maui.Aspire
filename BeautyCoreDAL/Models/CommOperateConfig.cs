using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommOperateConfig
{
    public Guid Pkey { get; set; }

    public int? PositionId { get; set; }

    public string? LogType { get; set; }

    public string? EmpId { get; set; }

    public int? Amount { get; set; }

    public double? Perc { get; set; }

    public string? HealItemNo { get; set; }

    public string? MedUnit { get; set; }

    public int? UnitBonus { get; set; }

    public int? PartsBonus { get; set; }

    public int? SingleBonus { get; set; }
}
