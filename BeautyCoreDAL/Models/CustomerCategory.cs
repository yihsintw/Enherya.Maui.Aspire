using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerCategory
{
    public string CatCode { get; set; } = null!;

    public string CustCatName { get; set; } = null!;

    public int? Item { get; set; }

    public bool IsNumGen { get; set; }
}
