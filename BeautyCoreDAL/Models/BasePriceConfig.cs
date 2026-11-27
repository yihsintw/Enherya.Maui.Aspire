using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class BasePriceConfig
{
    public string Status { get; set; } = null!;

    public int ItemNo { get; set; }

    public double CeilPerc { get; set; }

    public double FloorPerc { get; set; }

    public virtual ICollection<BasePriceApproval> BasePriceApprovals { get; set; } = new List<BasePriceApproval>();
}
