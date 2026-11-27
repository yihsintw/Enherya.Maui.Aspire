using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RecordExceptionItem
{
    public Guid Pkey { get; set; }

    public string? ExceptName { get; set; }

    public string? HealDetailNo { get; set; }

    public int? ItemLevel { get; set; }

    public string? ItemName { get; set; }
}
