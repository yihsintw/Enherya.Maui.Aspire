using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyDisfatCost
{
    public Guid Pkey { get; set; }

    public Guid? PkeyDisfat { get; set; }

    public string? ProdNo { get; set; }

    public int? Qty { get; set; }

    public string? Comment { get; set; }
}
