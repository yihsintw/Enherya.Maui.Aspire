using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommGroupPractitioner
{
    public Guid PkeyPractitioner { get; set; }

    public int AmountLevel { get; set; }

    public double Ratio { get; set; }

    public string Operator { get; set; } = null!;
}
