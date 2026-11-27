using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class HealEventCombo
{
    public Guid Pkey { get; set; }

    public string? HealDetailNo { get; set; }

    public string? HealDetailNoRel { get; set; }

    public string? DetailName { get; set; }

    public string? ItemName { get; set; }

    public string? MasterName { get; set; }

    public string? FullName { get; set; }

    public string? MethodCode { get; set; }

    public string? LogType { get; set; }

    public string? SaleType { get; set; }

    public int? Qty { get; set; }

    public int? SaleCount { get; set; }

    public int? SalePrice { get; set; }

    public int? Discount { get; set; }

    public int? DefinedPrice { get; set; }

    public int? BasePrice { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? ItemType { get; set; }

    public string? ProdNo { get; set; }

    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public string? ProdUnit { get; set; }

    public string? RootName { get; set; }

    public string? SubCatName { get; set; }

    public string? PartName { get; set; }

    public int? EventPrice { get; set; }
}
