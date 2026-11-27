using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysReceiptType
{
    public string ReceiptType { get; set; } = null!;

    public string? Description { get; set; }
}
