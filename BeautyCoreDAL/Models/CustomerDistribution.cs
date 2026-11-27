using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerDistribution
{
    public Guid DistKey { get; set; }

    public Guid InqueryKey { get; set; }

    public string CustName { get; set; } = null!;

    public int CompanyId { get; set; }

    public DateOnly ScheduleDate { get; set; }

    public int ScheduleHour { get; set; }

    public DateTime? Scheduletime { get; set; }

    public string EmpId { get; set; } = null!;

    public DateTime UpdateDate { get; set; }

    public string? EditorName { get; set; }

    public string? Comment { get; set; }

    public string? CountryName { get; set; }

    public string? CityName { get; set; }

    public virtual CustomerDailyInquery InqueryKeyNavigation { get; set; } = null!;
}
