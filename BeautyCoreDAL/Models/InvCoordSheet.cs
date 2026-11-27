using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class InvCoordSheet
{
    public int Pkey { get; set; }

    public string SheetType { get; set; } = null!;

    public int FromCompanyId { get; set; }

    public int ToCompanyId { get; set; }

    public string CreateName { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime? CompletedDate { get; set; }

    public DateTime? ShippingDate { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public string? UpdateName { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? TimeiPkeyCoord { get; set; }

    public virtual ICollection<InvCoordSheetItem> InvCoordSheetItems { get; set; } = new List<InvCoordSheetItem>();
}
