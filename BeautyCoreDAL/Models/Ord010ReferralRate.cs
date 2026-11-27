using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Ord010ReferralRate
{
    public Guid Pkey { get; set; }

    public string? ReferralUserName { get; set; }

    public string? ReferralUserId { get; set; }

    public double? ReferralRate { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }
}
