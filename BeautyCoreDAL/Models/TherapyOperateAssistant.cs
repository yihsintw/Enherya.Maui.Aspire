using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyOperateAssistant
{
    public Guid Pkey { get; set; }

    public Guid PkeyLog { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }
}
