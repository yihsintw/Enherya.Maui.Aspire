using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Cost1
{
    public double? LineItem { get; set; }

    public string? ProdNo { get; set; }

    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public string? ProdUnit { get; set; }

    public double? Price { get; set; }
}
