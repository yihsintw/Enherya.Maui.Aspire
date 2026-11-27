using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommCriticalItemH
{
    public Guid Pkey { get; set; }

    public int? ItemNo { get; set; }

    public string? MasterName { get; set; }

    public string? ItemName { get; set; }

    public string? HealItemNo { get; set; }

    public double? Perc { get; set; }

    public int? EffYear { get; set; }

    public int? EffMonth { get; set; }
}
