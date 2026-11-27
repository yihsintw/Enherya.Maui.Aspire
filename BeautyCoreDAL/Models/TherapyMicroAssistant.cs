using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyMicroAssistant
{
    public Guid Pkey { get; set; }

    public Guid PkeyMicro { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }
}
