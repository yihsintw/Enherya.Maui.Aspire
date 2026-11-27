using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrdSharedPaymentLog1
{
    public Guid Pkey { get; set; }

    public Guid PkeySharedPayment { get; set; }

    public string ItemType { get; set; } = null!;

    public string OrderNum { get; set; } = null!;

    public Guid ItemKey { get; set; }

    public string ProdNo { get; set; } = null!;

    public string ProdName { get; set; } = null!;

    public int SalePrice { get; set; }

    public int SharedPayment { get; set; }

    public int SharingPayment { get; set; }

    public string CreateName { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public virtual OrdSharedPayment PkeySharedPaymentNavigation { get; set; } = null!;
}
