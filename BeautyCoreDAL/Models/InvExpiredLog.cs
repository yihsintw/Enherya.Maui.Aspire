using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class InvExpiredLog
{
    public Guid Pkey { get; set; }

    public int Yr { get; set; }

    public int Mon { get; set; }

    public string ProdNo { get; set; } = null!;

    public string? ProdName { get; set; }

    public int ExpYr { get; set; }

    public int ExpMon { get; set; }

    public int Qty { get; set; }

    public string Status { get; set; } = null!;

    public string? Comment { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
