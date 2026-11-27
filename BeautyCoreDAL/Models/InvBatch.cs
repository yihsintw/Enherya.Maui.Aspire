using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class InvBatch
{
    public string BatchNo { get; set; } = null!;

    public string? BatchName { get; set; }
}
