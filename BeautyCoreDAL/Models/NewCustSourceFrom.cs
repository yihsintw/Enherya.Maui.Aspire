using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class NewCustSourceFrom
{
    public Guid Pkey { get; set; }

    public string? SourceFrom { get; set; }

    public int? ItemSort { get; set; }
}
