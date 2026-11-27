using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyDisfat
{
    public Guid Pkey { get; set; }

    public int? Classes { get; set; }

    public string? CreateId { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime? OperateDate { get; set; }

    public double? FlowCc { get; set; }

    public double? TotalAnesthesia { get; set; }

    public double? TotalJoule { get; set; }

    public double? BloodPressure { get; set; }

    public int? Pulse { get; set; }

    public string? HealthyStatus { get; set; }

    public double? OperateHours { get; set; }

    public string? Remarks { get; set; }

    public Guid? AppPkey { get; set; }

    public int? AnaesthesiaCost { get; set; }
}
