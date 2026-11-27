using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerDailyInquerySourceCity
{
    public string CityName { get; set; } = null!;

    public string CountryName { get; set; } = null!;

    public virtual CustomerDailyInquerySourceCountry CountryNameNavigation { get; set; } = null!;
}
