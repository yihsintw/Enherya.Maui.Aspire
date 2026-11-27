using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrderFilterHealItem
{
    public Guid HealItemId { get; set; }

    public Guid? FilterNameId { get; set; }

    public string? HealItemNo { get; set; }

    public string? HealNo { get; set; }

    public string? HasRecordLog { get; set; }

    public virtual OrderFilterName? FilterName { get; set; }
}
