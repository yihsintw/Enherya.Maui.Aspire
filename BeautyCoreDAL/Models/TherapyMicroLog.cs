using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyMicroLog
{
    public Guid Pkey { get; set; }

    public Guid? PkeyMicro { get; set; }

    public string? OperateStatus { get; set; }

    public DateOnly? MeasureDate { get; set; }

    public double? Weight { get; set; }

    public double? BodyFat { get; set; }

    public double? BloodPressure { get; set; }

    public int? Pulse { get; set; }

    public string? HealthyStatus { get; set; }
}
