using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class BasePriceApproval
{
    public Guid Pkey { get; set; }

    public string Status { get; set; } = null!;

    public string EmpId { get; set; } = null!;

    public string CreateId { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public virtual BasePriceConfig StatusNavigation { get; set; } = null!;
}
