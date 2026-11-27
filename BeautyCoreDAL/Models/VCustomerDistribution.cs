using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class VCustomerDistribution
{
    public string? EditorName { get; set; }

    public DateOnly InqueryDate { get; set; }

    public string SourceName { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public Guid DistKey { get; set; }

    public Guid InqueryKey { get; set; }

    public string CustName { get; set; } = null!;

    public int CompanyId { get; set; }

    public DateOnly ScheduleDate { get; set; }

    public int ScheduleHour { get; set; }

    public DateTime? Scheduletime { get; set; }

    public bool? HasApt { get; set; }

    public bool? Checkout { get; set; }

    public DateTime? CheckoutDatetime { get; set; }

    public DateTime? AppoitmentStartDateTime { get; set; }

    public string? Assignee { get; set; }

    public string? Comment { get; set; }
}
