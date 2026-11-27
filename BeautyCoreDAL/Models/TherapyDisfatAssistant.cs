using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyDisfatAssistant
{
    public Guid Pkey { get; set; }

    public Guid PkeyDisfat { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public double? Hours { get; set; }
}
