using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class HealDetail
{
    public string HealDetailNo { get; set; } = null!;

    public string? HealItemNo { get; set; }

    public string? HealPartNo { get; set; }

    public string? HealNo { get; set; }

    public string? DetailName { get; set; }

    public int? Qty { get; set; }

    public int? Fee { get; set; }

    public int? Bonus { get; set; }

    public string? Description { get; set; }

    public string? Instruction { get; set; }

    public string? ImgId { get; set; }

    public int? PackPrice { get; set; }

    public int? PackQty { get; set; }

    public int? UnitPrice { get; set; }

    public double? Volume { get; set; }

    public string? VolumeUnit { get; set; }

    public int? StandardCost { get; set; }

    public int? BasePackPrice { get; set; }

    public int? BaseUnitPrice { get; set; }

    public bool? IsDeleted { get; set; }

    public string? FullName { get; set; }

    public string? Unit { get; set; }

    public string? UseUnit { get; set; }

    public double? UseQty { get; set; }

    public bool? RecordLogNotNeeded { get; set; }

    public virtual HealItem? HealItemNoNavigation { get; set; }
}
