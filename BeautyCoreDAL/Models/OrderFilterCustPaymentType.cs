using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrderFilterCustPaymentType
{
    public Guid PaymentId { get; set; }

    public Guid FilterNameId { get; set; }

    public string PaymentType { get; set; } = null!;

    public virtual OrderFilterName FilterName { get; set; } = null!;
}
