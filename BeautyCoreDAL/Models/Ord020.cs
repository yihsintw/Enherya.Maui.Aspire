using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Ord020
{
    public Guid Pkey { get; set; }

    public string OrderPNum { get; set; } = null!;

    public string? CustId { get; set; }

    public string? CustName { get; set; }

    public string? PhoneHome { get; set; }

    public string? PhoneMobile { get; set; }

    public string? PhoneWork { get; set; }

    public string? Comment { get; set; }

    public double? SalePrice { get; set; }

    public string? PaymentType { get; set; }

    public bool IsClosed { get; set; }

    public bool IsPaidoff { get; set; }

    public bool IsClaimed { get; set; }

    public string? CreateId { get; set; }

    public DateTime CreateDate { get; set; }

    public string? UpdateId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? PriceType { get; set; }

    public virtual ICollection<Ord020Payment> Ord020Payments { get; set; } = new List<Ord020Payment>();
}
