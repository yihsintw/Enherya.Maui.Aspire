using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupKeepOv
{
    public Guid Skey { get; set; }

    public Guid Vkey { get; set; }

    public Guid Pkey { get; set; }

    public int? ReportYear { get; set; }

    public int? ReportMonth { get; set; }

    public int? CompanyId { get; set; }

    public string? EmpName { get; set; }

    public int? PreTaxAdjust { get; set; }

    public int? PostTaxAdjust { get; set; }

    public string? EmpId { get; set; }

    public string? CompanyName { get; set; }
}
