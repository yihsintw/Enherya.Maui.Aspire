using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RecordItemPractitionerService
{
    public Guid Pkey { get; set; }

    public int? RecordItemId { get; set; }

    public string? ServiceName { get; set; }

    public string? Unit { get; set; }

    public double? Qty { get; set; }

    public int? UnitPrice { get; set; }

    public Guid? PkeyPractitionerService { get; set; }

    public int? PositionId { get; set; }

    public virtual RecordItem? RecordItem { get; set; }
}
