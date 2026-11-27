using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyBodyLog
{
    public Guid Pkey { get; set; }

    public Guid? PkeyLog { get; set; }

    public string? TreatType { get; set; }

    public string? TreatPart { get; set; }

    public int? OperateCount { get; set; }

    public string? CreateId { get; set; }

    public DateOnly? CreateDate { get; set; }
}
