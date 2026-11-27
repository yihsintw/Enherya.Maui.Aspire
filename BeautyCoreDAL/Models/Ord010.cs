using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Ord010
{
    public Guid Pkey { get; set; }

    public string OrderNum { get; set; } = null!;

    public string CustId { get; set; } = null!;

    public bool PhotoshotCompare { get; set; }

    public bool PhoneAfterservice { get; set; }

    public string? CommentNoservice { get; set; }

    public int? PayableAmount { get; set; }

    public string? Memo { get; set; }

    public string CreateId { get; set; } = null!;

    public DateTime CreateDate { get; set; }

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

    public bool? SecretGarden { get; set; }

    public bool? TransferOut { get; set; }

    public string? TransferOutStore { get; set; }

    public string? TransferOutOrderNum { get; set; }

    public DateTime? TransferOutOrderNumCreateDate { get; set; }

    public string? TransferFromOrderNum { get; set; }

    public DateTime? TransferFromOrderNumCreateDate { get; set; }

    public bool? ResetFirstOrder { get; set; }

    public DateTime? ResetFirstOrderDate { get; set; }

    public virtual ICollection<Ord010Item> Ord010Items { get; set; } = new List<Ord010Item>();

    public virtual ICollection<Ord010Payment> Ord010Payments { get; set; } = new List<Ord010Payment>();

    public virtual ICollection<Ord020Item> Ord020Items { get; set; } = new List<Ord020Item>();
}
