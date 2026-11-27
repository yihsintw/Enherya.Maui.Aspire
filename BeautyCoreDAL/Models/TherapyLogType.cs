using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyLogType
{
    public string LogType { get; set; } = null!;

    public string? LogDescr { get; set; }

    public int? OrderItem { get; set; }
}
