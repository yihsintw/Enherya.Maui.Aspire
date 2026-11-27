using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class InvSharedItem
{
    public Guid Pkey { get; set; }

    public string? ProdNo { get; set; }

    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public string? ProdUnit { get; set; }

    public int? Qty { get; set; }

    public bool? IsClosed { get; set; }

    public string? CreateId { get; set; }

    public DateTime CreateDate { get; set; }

    public Guid? PkeyInv { get; set; }

    public string? ClosedId { get; set; }

    public DateTime? ClosedDate { get; set; }

    public string? Comment { get; set; }
}
