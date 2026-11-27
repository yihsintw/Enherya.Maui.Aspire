using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class VOrderFilterReceipt
{
    public Guid Pkey { get; set; }

    public string OrderNum { get; set; } = null!;

    public string CustId { get; set; } = null!;

    public bool PhotoshotCompare { get; set; }

    public bool PhoneAfterservice { get; set; }

    public string? Memo { get; set; }

    public string CreateId { get; set; } = null!;

    public bool? IsPaidoff { get; set; }

    public bool? IsClosed { get; set; }

    public bool IsActive { get; set; }

    public string? BeforeTherapy { get; set; }

    public string? AfterTherapy { get; set; }

    public bool IsApproved { get; set; }

    public string? CommType { get; set; }

    public int? PercComm { get; set; }

    public int? Commission { get; set; }

    public string? Auditor { get; set; }

    public bool? IsForceClosed { get; set; }

    public string? ForceClosedEmpId { get; set; }

    public DateOnly? ForceClosedDate { get; set; }

    public string? ForceUnclosedEmpId { get; set; }

    public DateOnly? ForceUnclosedDate { get; set; }

    public DateTime? ClosedDate { get; set; }

    public string? ClosedEmpId { get; set; }

    public int? Deposit { get; set; }

    public int? LeadDays { get; set; }

    public string? UpdateId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsTransferred { get; set; }

    public string? TransferStore { get; set; }

    public string? BasePriceStatus { get; set; }

    public DateTime? BasePriceApproveDate { get; set; }

    public string? BasePriceApproveName { get; set; }

    public DateTime? AuditDate { get; set; }

    public string? CustName { get; set; }

    public string? CreateUser { get; set; }

    public bool? HasSpecialItem { get; set; }

    public bool? HasSheetClaim { get; set; }

    public bool? HasReceiptClaim { get; set; }

    public bool HasSecretGarden { get; set; }

    public int Payment { get; set; }

    public int? SalePrice { get; set; }

    public DateTime OrderDate { get; set; }
}
