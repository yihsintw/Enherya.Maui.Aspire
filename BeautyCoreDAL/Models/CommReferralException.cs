using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommReferralException
{
    public string EmpId { get; set; } = null!;

    public string HealNo { get; set; } = null!;

    public string Stype { get; set; } = null!;

    public double? Perc { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }
}
