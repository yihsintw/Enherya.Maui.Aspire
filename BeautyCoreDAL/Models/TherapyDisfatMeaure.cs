using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyDisfatMeaure
{
    public Guid Pkey { get; set; }

    public Guid? PkeyLog { get; set; }

    public string? Part { get; set; }

    public string? MeasureLoc { get; set; }

    public string? LeftStatus { get; set; }

    public string? RightStatus { get; set; }
}
