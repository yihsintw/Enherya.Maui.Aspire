using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ProdSubCategory
{
    public Guid PkeySubCat { get; set; }

    public string ProdSubCat { get; set; } = null!;

    public bool Deleted { get; set; }

    public DateTime? UpdateDate { get; set; }

    public double? CommTsfFirst { get; set; }

    public double? CommTsfNext { get; set; }

    public Guid? PkeyRoot { get; set; }
}
