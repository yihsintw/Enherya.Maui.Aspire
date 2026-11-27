using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupAllOv
{
    public Guid Skey { get; set; }

    public Guid Vkey { get; set; }

    public int ReportYear { get; set; }

    public int ReportMonth { get; set; }

    public string? CompanyName { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public int? CompanyId { get; set; }

    public string? ClinicLocation { get; set; }

    public int? PerformanceBonus { get; set; }

    public int? OperationBonus { get; set; }

    public int? IncentiveBonus { get; set; }

    public int? ReferralBonus { get; set; }

    public int? GroupBonus { get; set; }

    public int? SurgeryBonus { get; set; }

    public int? SaleBonus { get; set; }

    public int? AnesthesiaBonus { get; set; }

    public int? PreBalance { get; set; }

    public int? Balance { get; set; }

    public string? IncomeTaxType { get; set; }

    public string? IncomeTaxType1 { get; set; }

    public string? PremiumType { get; set; }

    public string? PremiumType1 { get; set; }

    public int? HealthcarePremium { get; set; }

    public int? Salary { get; set; }

    public double? IncomeTaxWithheldRatio { get; set; }

    public double? HealthcareAmendmentRatio { get; set; }

    public int? IncomeTax { get; set; }

    public int? HealthcareAmendment { get; set; }

    public int? PreAdjust { get; set; }

    public int? PostAdjust { get; set; }

    public int? TaxWithheld { get; set; }

    public int? BankDeposit { get; set; }
}
