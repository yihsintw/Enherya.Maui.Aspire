using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrdSharedPaymentLog
{
    public Guid Pkey { get; set; }

    public string OrderType { get; set; } = null!;

    public string OrderNum { get; set; } = null!;

    public Guid ItemPkey { get; set; }

    public string ProdNo { get; set; } = null!;

    public int SharedPayment { get; set; }

    public int Sharing { get; set; }

    public DateTime CreateDate { get; set; }

    public string CreateId { get; set; } = null!;
}
