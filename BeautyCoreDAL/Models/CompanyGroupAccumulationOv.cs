using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupAccumulationOv
{
    public Guid Skey { get; set; }

    public Guid Vkey { get; set; }

    public Guid Pkey { get; set; }

    public int? ReportYear { get; set; }

    public int? ReportMonth { get; set; }

    public string? CompanyName { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public int? PreBalance { get; set; }

    public int? PreTaxAdjust { get; set; }

    public int? Balance { get; set; }

    public int? Salary { get; set; }

    public int? InsuranceAmount { get; set; }

    public DateTime CreateDate { get; set; }

    public string CreateUser { get; set; } = null!;

    public string? IncomeTaxType { get; set; }

    public string? PremiumType { get; set; }
}
