using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RecordOrderItem
{
    public Guid RecordItemId { get; set; }

    public int? RecordId { get; set; }

    public Guid? ItemId { get; set; }

    public string? OrderNum { get; set; }

    public virtual Ord010Item? Item { get; set; }

    public virtual Record? Record { get; set; }
}
