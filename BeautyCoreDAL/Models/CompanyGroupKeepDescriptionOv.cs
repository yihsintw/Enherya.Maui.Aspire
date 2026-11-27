using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupKeepDescriptionOv
{
    public Guid Skey { get; set; }

    public Guid Vkey { get; set; }

    public Guid Pkey { get; set; }

    public Guid KeepPkey { get; set; }

    public string? PropName { get; set; }

    public int ReportYear { get; set; }

    public int ReportMonth { get; set; }

    public int Amount { get; set; }

    public string Description { get; set; } = null!;

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
