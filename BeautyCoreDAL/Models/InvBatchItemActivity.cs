using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class InvBatchItemActivity
{
    public Guid Pkey { get; set; }

    public string ProdNo { get; set; } = null!;

    public string Action { get; set; } = null!;

    public string? BatchNo { get; set; }

    public string? OriginalBatchNo { get; set; }

    public DateOnly? ExpirationDate { get; set; }

    public DateOnly? OriginalExpirationDate { get; set; }

    public int? Qty { get; set; }

    public int? OriginalQty { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
