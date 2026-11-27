using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupOperationDoctorOv
{
    public Guid Skey { get; set; }

    public Guid Vkey { get; set; }

    public Guid Pkey { get; set; }

    public int CompanyId { get; set; }

    public int ReportYear { get; set; }

    public int ReportMonth { get; set; }

    public int? PositionId { get; set; }

    public string? PositionName { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public DateOnly? LastExecuteDate { get; set; }

    public string? OrderNum { get; set; }

    public string? CustName { get; set; }

    public string? CustType { get; set; }

    public int? SharedPayment { get; set; }

    public int? RecordId { get; set; }

    public bool? Merged { get; set; }

    public int? LogCount { get; set; }

    public bool? IsReviewed { get; set; }

    public int? Comm { get; set; }

    public int? AdjSharedPayment { get; set; }

    public bool? Referral { get; set; }

    public double? PercReferral { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
