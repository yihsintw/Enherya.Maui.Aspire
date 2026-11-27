using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Pos010Item
{
    public Guid Pkey { get; set; }

    public string? PosNo { get; set; }

    public string? ProdNo { get; set; }

    public string? SupProdNo { get; set; }

    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public string? ProdUnit { get; set; }

    public double? UnitPrice { get; set; }

    public int? Qty { get; set; }

    public double? SubTotal { get; set; }

    public string CreateId { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? UpdateId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool RecNotified { get; set; }

    public int? Discount { get; set; }

    public int? PosPrice { get; set; }

    public bool IsFree { get; set; }

    public virtual Pos010? PosNoNavigation { get; set; }
}
