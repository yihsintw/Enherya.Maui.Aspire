using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupDoctorBonu
{
    public Guid Pkey { get; set; }

    public int? ReportYear { get; set; }

    public int? ReportMonth { get; set; }

    public int? CompanyId { get; set; }

    public string? EmpName { get; set; }

    public int? Comm { get; set; }

    public bool? IsReviewed { get; set; }

    public int? Referral { get; set; }

    public int? OtherAdd { get; set; }

    public int? PaidClinicFee { get; set; }

    public int? Balance { get; set; }

    public double? SalaryFileRatio { get; set; }

    public int? SalaryFileAmount { get; set; }

    public int? IncomeTax { get; set; }

    public int? HealthcareInsuranceAmendment { get; set; }

    public int? OtherSubstract { get; set; }

    public int? Deductible { get; set; }

    public int? BankDeposit { get; set; }
}
