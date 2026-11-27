using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrderFilterException
{
    public Guid ExceptionId { get; set; }

    public Guid? FilterNameId { get; set; }

    public string? OrderNum { get; set; }

    public virtual OrderFilterName? FilterName { get; set; }
}
