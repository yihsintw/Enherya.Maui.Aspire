using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RecordItemProd
{
    public Guid Pkey { get; set; }

    public int? RecordItemId { get; set; }

    public string? ProdNo { get; set; }

    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public double? Qty { get; set; }

    public int? UnitPrice { get; set; }

    public string? ProdUnit { get; set; }

    public Guid? PkeyProdRecord { get; set; }

    public virtual RecordItem? RecordItem { get; set; }

    public virtual ICollection<RecordItemProdOrdItem> RecordItemProdOrdItems { get; set; } = new List<RecordItemProdOrdItem>();
}
