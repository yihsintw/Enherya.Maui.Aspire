using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerDailyInqueryArea
{
    public string CountryName { get; set; } = null!;

    public string CityName { get; set; } = null!;

    public Guid InqueryKey { get; set; }

    public int? CustomerNumber { get; set; }

    public virtual CustomerDailyInquery InqueryKeyNavigation { get; set; } = null!;
}
