using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Inv010
{
    public Guid Pkey { get; set; }

    public string? Status { get; set; }

    public Guid? PkeyRecItems { get; set; }

    public string? ProdNo { get; set; }

    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public string? ProdUnit { get; set; }

    public int? Qty { get; set; }

    public DateTime CreateDate { get; set; }

    public string? CreateId { get; set; }

    public string? ClaimType { get; set; }

    public string? OrderType { get; set; }

    public string? OrderNum { get; set; }

    public double? UnitPrice { get; set; }

    public Guid? PkeyOrditem { get; set; }

    public int? ClaimNo { get; set; }

    public string? PosNo { get; set; }

    public Guid? PkeyPosItem { get; set; }

    public string? PosNoTimei { get; set; }

    public int? PkeyCoord { get; set; }

    public int? PkeyCoordItem { get; set; }

    public string? Comment { get; set; }

    public int? ReceivingCost { get; set; }

    public virtual Rec010Item? PkeyRecItemsNavigation { get; set; }
}
