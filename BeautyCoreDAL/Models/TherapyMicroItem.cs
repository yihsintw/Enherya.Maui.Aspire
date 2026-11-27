using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyMicroItem
{
    public Guid Pkey { get; set; }

    public Guid? MicroPkey { get; set; }

    public string? HealDetailNo { get; set; }

    public string? Comment { get; set; }

    public string? Doctor { get; set; }

    public string? Operator { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateOnly? InjectDate { get; set; }

    public string? InjectLoc { get; set; }

    public double? TotalVol { get; set; }

    public double? AfterVol { get; set; }

    public string? Unit { get; set; }

    public Guid? AppPkey { get; set; }

    public bool? IsComplete { get; set; }

    public int? InjectCount { get; set; }

    public virtual TherapyMicro? MicroPkeyNavigation { get; set; }
}
