using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrdSharedPaymentOrdPayment
{
    public Guid Pkey { get; set; }

    public Guid? PkeySharedPayment { get; set; }

    public Guid? PkeyOrd010Payment { get; set; }
}
