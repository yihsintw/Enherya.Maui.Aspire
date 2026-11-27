using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ReportName
{
    public string KeyName { get; set; } = null!;

    public string ReportName1 { get; set; } = null!;

    public int? ItemNo { get; set; }

    public bool Active { get; set; }
}
