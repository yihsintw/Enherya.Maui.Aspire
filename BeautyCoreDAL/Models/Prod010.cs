using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Prod010
{
    public string ProdNo { get; set; } = null!;

    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public string? ProdUnit { get; set; }

    public string? Comment { get; set; }

    public string CreateId { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public double SalePrice { get; set; }

    public Guid? PkeyCat { get; set; }

    public string? ImgId { get; set; }

    public double? PriceNon { get; set; }

    public double? PriceStaff { get; set; }

    public Guid? PkeySubCat { get; set; }

    public Guid? PkeyRoot { get; set; }

    public double? SafeStock { get; set; }

    public int? OperateCost { get; set; }

    public bool? CriticalItem { get; set; }

    public bool? SaleItem { get; set; }

    public int? BaseSalePrice { get; set; }

    public int? BasePriceStaff { get; set; }

    public int? BasePriceNon { get; set; }

    public bool? IsDeleted { get; set; }

    public bool? TimeiExcluded { get; set; }

    public bool NeedUnify { get; set; }

    public int? UnitCost { get; set; }

    public double? PercTsfInit { get; set; }

    public double? PercTsfNext { get; set; }

    public double? PercConsult { get; set; }

    public double? PercMedicare { get; set; }

    public bool SpecialItem { get; set; }

    public virtual ProdCategory? PkeyCatNavigation { get; set; }

    public virtual ICollection<Prod010Memo> Prod010Memos { get; set; } = new List<Prod010Memo>();
}
