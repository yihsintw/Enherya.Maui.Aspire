using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrderFilterCustCustId
{
    public Guid CustId { get; set; }

    public Guid? FilterNameId { get; set; }

    public string? CustId1 { get; set; }

    public virtual OrderFilterName? FilterName { get; set; }
}
