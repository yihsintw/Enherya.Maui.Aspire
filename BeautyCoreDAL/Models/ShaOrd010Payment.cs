using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ShaOrd010Payment
{
    public Guid Akey { get; set; }

    public Guid Pkey { get; set; }

    public string? OrderNum { get; set; }

    public string? PaymentType { get; set; }

    public int? Amount { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? InvoiceType { get; set; }

    public string? InvoiceNo { get; set; }

    public bool IsApproved { get; set; }

    public DateOnly? ApprovedDate { get; set; }

    public string? ApprovedEmpId { get; set; }

    public DateOnly? AccountingDate { get; set; }

    public DateOnly? UnapprovedDate { get; set; }

    public string? UnapprovedEmpId { get; set; }

    public bool? IsReviewed { get; set; }

    public string? RouteNum { get; set; }

    public string? RefundType { get; set; }

    public string Action { get; set; } = null!;

    public string ActionId { get; set; } = null!;

    public DateTime ActionDate { get; set; }

    public Guid? PkeySharedPayment { get; set; }

    public bool? IsSharedPayment { get; set; }

    public string? AppName { get; set; }
}
