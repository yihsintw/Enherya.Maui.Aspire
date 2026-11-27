using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerDailyInquerySource
{
    public string SourceName { get; set; } = null!;

    public int SortBy { get; set; }
}
