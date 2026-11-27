using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommGroupManager
{
    public Guid PkeyManager { get; set; }

    public int AmountLevel { get; set; }

    public double Ratio { get; set; }

    public double PresetAmount { get; set; }

    public string Operator { get; set; } = null!;
}
