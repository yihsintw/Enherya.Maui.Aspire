using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysTherapyStatus
{
    public string TherapyStatus { get; set; } = null!;

    public string? Description { get; set; }
}
