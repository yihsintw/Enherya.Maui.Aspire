using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrdReceiptLog
{
    public Guid Pkey { get; set; }

    public string LogType { get; set; } = null!;

    public string OrderNum { get; set; } = null!;

    public string? CustName { get; set; }

    public DateTime OrderDate { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
