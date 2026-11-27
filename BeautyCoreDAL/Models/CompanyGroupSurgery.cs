using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupSurgery
{
    public Guid Pkey { get; set; }

    public int ReportYear { get; set; }

    public int ReportMonth { get; set; }

    public int? CompanyId { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public int? Bonus { get; set; }

    public double? ServiceHours { get; set; }

    public double? WeighRate { get; set; }

    public int? BoardMonths { get; set; }

    public string? Memo { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
