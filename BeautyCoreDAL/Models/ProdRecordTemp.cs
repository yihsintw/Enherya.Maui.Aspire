using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ProdRecordTemp
{
    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public string? ProdUnit { get; set; }

    public string? ProdNo { get; set; }

    public int? UnitPrice { get; set; }
}
