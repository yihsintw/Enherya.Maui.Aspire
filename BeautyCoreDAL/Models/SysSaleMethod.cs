using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysSaleMethod
{
    public string MethodCode { get; set; } = null!;

    public string? MethodDescription { get; set; }

    public virtual ICollection<Ord010Item> Ord010Items { get; set; } = new List<Ord010Item>();
}
