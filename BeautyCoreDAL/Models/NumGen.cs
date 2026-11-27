using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class NumGen
{
    public string NumType { get; set; } = null!;

    public int NextNum { get; set; }

    public string? NumFormat { get; set; }

    public string? Description { get; set; }

    public string? Prefix { get; set; }
}
