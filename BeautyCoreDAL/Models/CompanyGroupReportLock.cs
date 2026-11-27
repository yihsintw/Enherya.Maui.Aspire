using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupReportLock
{
    public Guid Pkey { get; set; }

    public int? CompanyId { get; set; }

    public string ReportType { get; set; } = null!;

    public int ReportYear { get; set; }

    public int ReportMonth { get; set; }

    public bool IsLocked { get; set; }

    public string? ReportLockedUser { get; set; }

    public DateTime? ReportLockedTime { get; set; }

    public string? ReportUnlockedUser { get; set; }

    public DateTime? ReportUnlockedTime { get; set; }

    public string CerateUser { get; set; } = null!;

    public DateTime CreateTime { get; set; }
}
