using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Prod010Memo
{
    public Guid Pkey { get; set; }

    public string ProdNo { get; set; } = null!;

    public string? Memo { get; set; }

    public string? CreateName { get; set; }

    public DateTime CreateDate { get; set; }

    public virtual Prod010 ProdNoNavigation { get; set; } = null!;
}
