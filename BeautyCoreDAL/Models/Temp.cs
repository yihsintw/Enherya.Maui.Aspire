using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Temp
{
    public string ProdNo { get; set; } = null!;

    public string? ProdName { get; set; }

    public string? RootName { get; set; }

    public string? CatName { get; set; }

    public int? QtyStart { get; set; }

    public int? QtyAdd { get; set; }

    public int? QtyRemove { get; set; }

    public int? QtyAudit { get; set; }

    public int? UnitPrice { get; set; }
}
