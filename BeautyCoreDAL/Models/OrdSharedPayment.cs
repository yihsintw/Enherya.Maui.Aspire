using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrdSharedPayment
{
    public Guid Pkey { get; set; }

    public string OrderNum { get; set; } = null!;

    public int SalePrice { get; set; }

    public int Payment { get; set; }

    public int HealSharedPayment { get; set; }

    public int ProdSharedPayment { get; set; }

    public string CreateName { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public int? PaymentYear { get; set; }

    public int? PaymentMonth { get; set; }

    public virtual ICollection<OrdSharedPaymentLog1> OrdSharedPaymentLog1s { get; set; } = new List<OrdSharedPaymentLog1>();
}
