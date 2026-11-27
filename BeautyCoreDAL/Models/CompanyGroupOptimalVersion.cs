using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupOptimalVersion
{
    public Guid Pkey { get; set; }

    public Guid Vkey { get; set; }

    public int ReportYear { get; set; }

    public int ReportMonth { get; set; }

    public string UpdateUser { get; set; } = null!;

    public DateTime UpdateDate { get; set; }
}
