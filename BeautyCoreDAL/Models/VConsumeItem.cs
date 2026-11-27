using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class VConsumeItem
{
    public Guid Pkey { get; set; }

    public string? HealDetailNo { get; set; }

    public string? ItemName { get; set; }

    public int? SalePrice { get; set; }

    public int SharedPayment { get; set; }

    public string? SaleUnit { get; set; }

    public int? SaleQty { get; set; }

    public string? ConsumeUnit { get; set; }

    public double? ConsumeUnitQty { get; set; }

    public double? TotalConsumeQty { get; set; }

    public double CompletedConsumeQty { get; set; }

    public double? AvailableUseQty { get; set; }

    public double? Balance { get; set; }
}
