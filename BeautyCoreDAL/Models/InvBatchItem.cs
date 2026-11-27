using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class InvBatchItem
{
    public string ProdNo { get; set; } = null!;

    public string BatchNo { get; set; } = null!;

    public DateOnly ExpirationDate { get; set; }

    public int? Qty { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UpdateUser { get; set; }

    public DateTime? UpdateDate { get; set; }
}
