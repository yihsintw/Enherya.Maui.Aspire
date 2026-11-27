using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupOperationNurseAssist
{
    public Guid Pkey { get; set; }

    public int CompanyId { get; set; }

    public int ReportYear { get; set; }

    public int ReportMonth { get; set; }

    public int? PositionId { get; set; }

    public string? PositionName { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public DateOnly? ExecuteDate { get; set; }

    public string? CustName { get; set; }

    public string? DoctorName { get; set; }

    public string? OrderNum { get; set; }

    public string? DetailName { get; set; }

    public string? ServicePeriod { get; set; }

    public double? ServiceHours { get; set; }

    public int? ServicePay { get; set; }

    public bool? IsReviewed { get; set; }

    public int? PayPerHour { get; set; }

    public double? ServiceHoursReviewed { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
