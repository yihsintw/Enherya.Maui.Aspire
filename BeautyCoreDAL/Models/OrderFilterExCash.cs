using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrderFilterExCash
{
    public Guid ExCashId { get; set; }

    public Guid FilterNameId { get; set; }

    public string OrderNum { get; set; } = null!;

    public virtual OrderFilterName FilterName { get; set; } = null!;
}
