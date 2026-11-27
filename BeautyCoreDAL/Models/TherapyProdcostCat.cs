using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyProdcostCat
{
    public Guid PkeySubCat { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? ExpYear { get; set; }

    public int? ExpMonth { get; set; }
}
