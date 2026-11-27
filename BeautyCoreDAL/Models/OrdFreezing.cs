using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrdFreezing
{
    public int Yr { get; set; }

    public int Mon { get; set; }

    public bool IsFreezing { get; set; }

    public DateTime DateUpdated { get; set; }

    public string? UpdateUser { get; set; }
}
