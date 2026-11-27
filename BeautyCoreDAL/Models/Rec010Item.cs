using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Rec010Item
{
    public Guid Pkey { get; set; }

    public string? RecNo { get; set; }

    public string? PosNo { get; set; }

    public Guid? PkeyPos010Items { get; set; }

    public string? ProdNo { get; set; }

    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public string? ProdUnit { get; set; }

    public int? Qty { get; set; }

    public virtual ICollection<Inv010> Inv010s { get; set; } = new List<Inv010>();
}
