using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyBodyPart
{
    public string TreatGroup { get; set; } = null!;

    public string TreatPart { get; set; } = null!;

    public int OperateCount { get; set; }

    public int OrderItem { get; set; }
}
