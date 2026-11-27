using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ShaOrd010Item
{
    public Guid Akey { get; set; }

    public Guid Pkey { get; set; }

    public Guid OrdPkey { get; set; }

    public string? HealDetailNo { get; set; }

    public string? MethodCode { get; set; }

    public int? Qty { get; set; }

    public int? SaleCount { get; set; }

    public int? SalePrice { get; set; }

    public int? Discount { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? AdditionalItems { get; set; }

    public bool IsClosed { get; set; }

    public string? ClosedEmpId { get; set; }

    public DateOnly? ClosedDate { get; set; }

    public int? CommTsfCount { get; set; }

    public string? SaleType { get; set; }

    public Guid? Ckey { get; set; }

    public Guid? ParentCkey { get; set; }

    public int? OriginalSalePrice { get; set; }

    public int? OriginalDiscount { get; set; }

    public string? CombinedName { get; set; }

    public string? TherapyStatus { get; set; }

    public int? DefinedPrice { get; set; }

    public string? LogType { get; set; }

    public int? BasePrice { get; set; }

    public int? SharedPayment { get; set; }

    public string? DetailName { get; set; }

    public string? ItemName { get; set; }

    public string? MasterName { get; set; }

    public string? FullName { get; set; }

    public string Action { get; set; } = null!;

    public string ActionId { get; set; } = null!;

    public DateTime ActionDate { get; set; }

    public string? AppName { get; set; }
}
