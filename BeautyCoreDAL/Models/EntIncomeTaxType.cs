using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class EntIncomeTaxType
{
    public Guid Pkey { get; set; }

    public string? IncomeTaxType { get; set; }

    public string? Description { get; set; }
}
