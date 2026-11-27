using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommOperationAdjustum
{
    public int Id { get; set; }

    public Guid? PkeyOrdItem { get; set; }

    public string? HealDetailNo { get; set; }

    public string? MasterName { get; set; }

    public string? ItemName { get; set; }

    public string? PartName { get; set; }

    public string? DetailName { get; set; }

    public double? Ratio { get; set; }

    public string? CreateName { get; set; }

    public DateTime? CreateDate { get; set; }
}
