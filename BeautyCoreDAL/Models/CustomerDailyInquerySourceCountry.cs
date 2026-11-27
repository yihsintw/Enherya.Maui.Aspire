using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerDailyInquerySourceCountry
{
    public string CountryName { get; set; } = null!;

    public virtual ICollection<CustomerDailyInquerySourceCity> CustomerDailyInquerySourceCities { get; set; } = new List<CustomerDailyInquerySourceCity>();
}
