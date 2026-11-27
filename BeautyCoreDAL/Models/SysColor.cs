using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysColor
{
    public string FunctionName { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public int? A { get; set; }

    public int? R { get; set; }

    public int? G { get; set; }

    public int? B { get; set; }
}
