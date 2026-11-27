using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Ord020Item
{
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

    public int? Discount { get; set; }

    public int? SystemPrice { get; set; }

    public int? SaleBasePrice { get; set; }

    public Guid? ParentPkey { get; set; }

    public string? EventNo { get; set; }

    public int? EventPrice { get; set; }

    public int? EventSalePrice { get; set; }

    public virtual Ord010? OrderPNumNavigation { get; set; }
}
