using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommNurseBoard
{
    public string EmpId { get; set; } = null!;

    public string? EmpName { get; set; }

    public int? BoardYear { get; set; }

    public int? BoardMonth { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }
}
