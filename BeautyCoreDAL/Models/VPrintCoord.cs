using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class VPrintCoord
{
    public int? TimeiPkeyCoord { get; set; }

    public string SheetType { get; set; } = null!;

    public string? FromCompany { get; set; }

    public string? ToCompany { get; set; }

    public bool IsCompleted { get; set; }

    public string CreateName { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public DateTime? CompletedDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UpdateName { get; set; }

    public string ProdNo { get; set; } = null!;

    public string? ProdName { get; set; }

    public int Qty { get; set; }
}
