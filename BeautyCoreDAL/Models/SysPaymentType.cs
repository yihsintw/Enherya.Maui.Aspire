using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysPaymentType
{
    public string PaymentType { get; set; } = null!;

    public string? Description { get; set; }

    public int LineItem { get; set; }
}
