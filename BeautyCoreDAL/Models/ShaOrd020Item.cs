using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ShaOrd020Item
{
    public Guid Akey { get; set; }

    public Guid Pkey { get; set; }

    public string? OrderPNum { get; set; }

    public string? ProdNo { get; set; }

    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public string? ProdUnit { get; set; }

    public int? Qty { get; set; }

    public double? UnitPrice { get; set; }

    public bool? IsClaimed { get; set; }

    public Guid? PkeyClaimed { get; set; }

    public string? PriceType { get; set; }

    public string? SaleType { get; set; }

    public int? DefinedPrice { get; set; }

    public int? BasePrice { get; set; }

    public int? SharedPayment { get; set; }

    public int? SalePrice { get; set; }

    public string? SubCatName { get; set; }

    public string? RootName { get; set; }

    public string? FullName { get; set; }

    public string Action { get; set; } = null!;

    public string ActionId { get; set; } = null!;

    public DateTime ActionDate { get; set; }

    public int? Discount { get; set; }

    public int? SystemPrice { get; set; }

    public int? SaleBasePrice { get; set; }

    public string? AppName { get; set; }
}
