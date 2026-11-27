using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommNurseBoardWeigh
{
    public int BoardYear { get; set; }

    public string WeighOperator { get; set; } = null!;

    public double? WeighRate { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }
}
