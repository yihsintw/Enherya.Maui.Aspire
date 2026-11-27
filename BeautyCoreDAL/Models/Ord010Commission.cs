using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Ord010Commission
{
    public Guid Pkey { get; set; }

    public string? OrderNum { get; set; }

    public string? BonusType { get; set; }

    public string? EmpId { get; set; }

    public double? PercGeneral { get; set; }

    public double? PercCredit { get; set; }

    public double? PercCash { get; set; }

    public double? BaseBonus { get; set; }

    public double? BonusHour { get; set; }

    public double? PercTransfer1 { get; set; }

    public double? PercTransfer2 { get; set; }

    public int? TransferCount { get; set; }

    public double? Amount { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public Guid? PkeyOrditem { get; set; }

    public int? PositionId { get; set; }
}
