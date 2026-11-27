using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerReason
{
    public Guid Pkey { get; set; }

    public string? Reason { get; set; }
}
