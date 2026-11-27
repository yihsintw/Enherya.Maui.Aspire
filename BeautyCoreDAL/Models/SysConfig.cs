using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysConfig
{
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? StrVal { get; set; }

    public int? IntVal { get; set; }

    public DateTime? IntDate { get; set; }

    public DateTime? DateVal { get; set; }
}
