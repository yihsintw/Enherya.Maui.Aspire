using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerSource
{
    public Guid Pkey { get; set; }

    public string? Source { get; set; }

    public int? ItemNo { get; set; }
}
