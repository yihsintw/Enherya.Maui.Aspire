using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class InvClosed
{
    public Guid Pkey { get; set; }

    public Guid? PkeyClosedDate { get; set; }

    public Guid? PkeyCat { get; set; }

    public string? ProdNo { get; set; }

    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public string? ProdUnit { get; set; }

    public int? QtyClosed { get; set; }

    public int? QtyAdd { get; set; }

    public int? QtyRemove { get; set; }

    public int? QtyShared { get; set; }

    public int? Bias { get; set; }

    public int? RealStock { get; set; }

    public double? SaleAmount { get; set; }

    public int? SaleQty { get; set; }

    public int? QtyPublic { get; set; }

    public int? AvgPrice { get; set; }

    public int? QtyUsed { get; set; }

    public int? QtyInstock { get; set; }

    public int? Yr { get; set; }

    public int? Mon { get; set; }

    public int? QtyTemp { get; set; }

    public Guid? PkeyRoot { get; set; }

    public string? RootName { get; set; }

    public string? CatName { get; set; }

    public int? EndCost { get; set; }

    public virtual InvClosedDate? PkeyClosedDateNavigation { get; set; }
}
