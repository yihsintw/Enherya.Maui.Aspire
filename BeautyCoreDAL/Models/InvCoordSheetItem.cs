using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class InvCoordSheetItem
{
    public int Pkey { get; set; }

    public int PkeyCoord { get; set; }

    public string ProdNo { get; set; } = null!;

    public int Qty { get; set; }

    public bool IsCompleted { get; set; }

    public int? TimeiPkeyCoord { get; set; }

    public int? TimeiPkeyCoordItem { get; set; }

    public int? UnitPrice { get; set; }

    public string? ProdName { get; set; }

    public virtual InvCoordSheet PkeyCoordNavigation { get; set; } = null!;
}
