using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommAnesthCost
{
    public Guid Pkey { get; set; }

    public double? Hour { get; set; }

    public int? DoctorCost { get; set; }

    public int? NurseCost { get; set; }
}
