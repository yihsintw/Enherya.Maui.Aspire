using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RecordItemAnesthetist
{
    public Guid AnesthetistItemId { get; set; }

    public int RecordItemId { get; set; }

    public string AnesthetistId { get; set; } = null!;

    public string AnesthetistName { get; set; } = null!;

    public string CreateUser { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public double? ShareRatio { get; set; }

    public int? Cost { get; set; }

    public string? PositionName { get; set; }

    public int? PositionCost { get; set; }

    public int? PositionId { get; set; }

    public int? AdjCost { get; set; }

    public bool? IsAdjusted { get; set; }

    public string? AdjUser { get; set; }

    public DateTime? AdjDate { get; set; }

    public virtual RecordItem RecordItem { get; set; } = null!;
}
