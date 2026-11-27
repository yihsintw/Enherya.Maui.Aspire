using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommEventCompleted
{
    public Guid Pkey { get; set; }

    public int ReportYear { get; set; }

    public int ReportMonth { get; set; }

    public string EmpId { get; set; } = null!;

    public string EmpName { get; set; } = null!;

    public double CompletedRate { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? UpdateUser { get; set; }

    public DateTime? UpdateDate { get; set; }
}
