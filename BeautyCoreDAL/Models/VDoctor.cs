using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class VDoctor
{
    public string EmpId { get; set; } = null!;

    public string? EmpName { get; set; }

    public string? Email { get; set; }

    public int PositionId { get; set; }

    public string Position { get; set; } = null!;
}
