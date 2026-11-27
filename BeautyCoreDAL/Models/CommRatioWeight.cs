using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommRatioWeight
{
    public Guid Pkey { get; set; }

    public int CommYear { get; set; }

    public int CommMonth { get; set; }

    public double RatioSale { get; set; }

    public double RatioExecute { get; set; }

    public string UpdateUser { get; set; } = null!;

    public DateTime UpdateDate { get; set; }
}
