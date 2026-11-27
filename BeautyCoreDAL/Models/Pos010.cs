using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Pos010
{
    public string PosNo { get; set; } = null!;

    public string? SupNo { get; set; }

    public string? Contact { get; set; }

    public string? ContactPhone { get; set; }

    public string? ContactPhoneExt { get; set; }

    public string? ContactEmail { get; set; }

    public DateTime? ReqDate { get; set; }

    public double? PurchasePrice { get; set; }

    public string? Comment { get; set; }

    public bool IsClosed { get; set; }

    public DateTime? ClosedDate { get; set; }

    public string CreateId { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? UpdateId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? SupOrderNo { get; set; }

    public bool FromTimei { get; set; }

    public string? CreateName { get; set; }

    public string? UpdateName { get; set; }

    public virtual ICollection<Pos010Item> Pos010Items { get; set; } = new List<Pos010Item>();
}
