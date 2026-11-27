using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupOperationOv
{
    public Guid Skey { get; set; }

    public Guid Vkey { get; set; }

    public Guid Pkey { get; set; }

    public int CompanyId { get; set; }

    public int ReportYear { get; set; }

    public int ReportMonth { get; set; }

    public int? PositionId { get; set; }

    public string? PositionName { get; set; }

    public string? EmpName { get; set; }

    public int? TotalAmount { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? EmpId { get; set; }
}
