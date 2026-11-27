using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupReferralOv
{
    public Guid Skey { get; set; }

    public Guid Vkey { get; set; }

    public Guid Pkey { get; set; }

    public int CompanyId { get; set; }

    public int ReportYear { get; set; }

    public int ReportMonth { get; set; }

    public DateOnly? IssueDate { get; set; }

    public string? ReferralName { get; set; }

    public string? ReferralId { get; set; }

    public string? CustName { get; set; }

    public string? OrderNum { get; set; }

    public int? SalePrice { get; set; }

    public bool? InitOrder { get; set; }

    public double? ReferralRate { get; set; }

    public int? TotalAmount { get; set; }

    public int? MatchCondition { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? EmpId { get; set; }
}
