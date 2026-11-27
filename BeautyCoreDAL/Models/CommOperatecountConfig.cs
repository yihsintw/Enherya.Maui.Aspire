using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommOperatecountConfig
{
    public Guid Pkey { get; set; }

    public string? TreatGroup { get; set; }

    public int? OperateCount { get; set; }

    public int? Bonus { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }
}
