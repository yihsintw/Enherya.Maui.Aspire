using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrderFilterCustReceipt
{
    public Guid ReceiptId { get; set; }

    public Guid FilterNameId { get; set; }

    public string ReceiptType { get; set; } = null!;

    public virtual OrderFilterName FilterName { get; set; } = null!;
}
