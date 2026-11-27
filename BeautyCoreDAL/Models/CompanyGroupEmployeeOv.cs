using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupEmployeeOv
{
    public Guid Skey { get; set; }

    public Guid Vkey { get; set; }

    public Guid Pkey { get; set; }

    public int? ReportYear { get; set; }

    public int? ReportMonth { get; set; }

    public int? CompanyId { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public string? Position { get; set; }

    public string? CompanyName { get; set; }

    public int? HealthcarePremium { get; set; }

    public double? IncomeFileRatio { get; set; }

    public double? IncomeTaxWithheldRatio { get; set; }

    public double? HealthInsuranceWithheldRatio { get; set; }

    public int? Salary { get; set; }

    public string? IncomeTaxType { get; set; }

    public string? PremiumType { get; set; }

    public int? GuaranteeSalary { get; set; }

    public double? BonusRatio { get; set; }
}
