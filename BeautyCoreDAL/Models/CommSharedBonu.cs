using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommSharedBonu
{
    public Guid ItemPkey { get; set; }

    public string? HealDetailNo { get; set; }

    public string? ItemName { get; set; }

    public string? OrderNum { get; set; }

    public int? ItemBonus { get; set; }

    public int? SharedBonus { get; set; }

    public int? Bonus { get; set; }

    public double? Qty { get; set; }

    public int? UnitBonus { get; set; }

    public DateTime CreateDate { get; set; }

    public bool Completed { get; set; }

    public string? EmpId { get; set; }

    public int ReportYear { get; set; }

    public int? ReportMonth { get; set; }

    public int? ItemPrice { get; set; }

    public int? SharedPayment { get; set; }
}
