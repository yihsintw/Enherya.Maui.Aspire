using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanySummaryEmployee
{
    public Guid Pkey { get; set; }

    public int? ReportYear { get; set; }

    public int? ReportMonth { get; set; }

    public string EmpId { get; set; } = null!;

    public string? EmpName { get; set; }

    public int? Salary { get; set; }

    public string? CompanyName { get; set; }

    public int? HealthcarePremium { get; set; }

    public double? IncomeFileRatio { get; set; }

    public double? IncomeTaxWithheldRatio { get; set; }

    public double? HealthInsuranceWithheldRatio { get; set; }

    public string? IncomeTaxType { get; set; }

    public string? PremiumType { get; set; }

    public int? GuaranteeSalary { get; set; }

    public double? BonusRatio { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
