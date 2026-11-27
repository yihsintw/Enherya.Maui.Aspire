using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrderFilterOrderNumber
{
    public Guid OrderNumberId { get; set; }

    public Guid? FilterNameId { get; set; }

    public string? OrderNum { get; set; }

    public virtual OrderFilterName? FilterName { get; set; }
}
