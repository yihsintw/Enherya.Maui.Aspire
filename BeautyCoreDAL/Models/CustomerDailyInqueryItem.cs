using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerDailyInqueryItem
{
    public string ItemName { get; set; } = null!;

    public int SortBy { get; set; }
}
