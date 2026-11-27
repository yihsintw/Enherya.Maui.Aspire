using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommCriticalItemP
{
    public Guid Pkey { get; set; }

    public int? ItemNo { get; set; }

    public string? ProdNo { get; set; }

    public string? ProdName { get; set; }

    public double? Perc { get; set; }

    public int? EffYear { get; set; }

    public int? EffMonth { get; set; }
}
