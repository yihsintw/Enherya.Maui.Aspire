using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Company
{
    public Guid Pkey { get; set; }

    public string? CompanyName { get; set; }

    public string? Address { get; set; }

    public string? PhoneWork { get; set; }

    public string? PhoneFax { get; set; }

    public int? StoreId { get; set; }

    public string? StoreName { get; set; }

    public string? BranchName { get; set; }
}
