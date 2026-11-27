using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class EntPremiumType
{
    public Guid Pkey { get; set; }

    public string? PremiumType { get; set; }

    public string? Description { get; set; }
}
