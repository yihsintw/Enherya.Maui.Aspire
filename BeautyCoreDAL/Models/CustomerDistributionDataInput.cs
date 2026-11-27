using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerDistributionDataInput
{
    public Guid Pkey { get; set; }

    public Guid? SearchKey { get; set; }

    public DateOnly? ScheduleDate { get; set; }

    public string? CustName { get; set; }

    public string? EditorName { get; set; }

    public string? ItemName { get; set; }

    public DateTime InputDate { get; set; }

    public DateOnly? InqueryDate { get; set; }
}
