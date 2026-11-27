using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommGroupNumberRatio
{
    public Guid PkeyRatio { get; set; }

    public int GroupNum { get; set; }

    public int AmountLevel { get; set; }

    public double Ratio { get; set; }

    public string Operator { get; set; } = null!;

    public virtual CommGroupNumber GroupNumNavigation { get; set; } = null!;
}
