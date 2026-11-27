using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Ord020Payment
{
    public Guid Pkey { get; set; }

    public string? OrderPNum { get; set; }

    public string? PaymentType { get; set; }

    public int? Amount { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? InvoiceType { get; set; }

    public string? InvoiceNo { get; set; }

    public virtual Ord020? OrderPNumNavigation { get; set; }
}
