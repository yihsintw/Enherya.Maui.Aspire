using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ReportPermission
{
    public Guid Pkey { get; set; }

    public string EmpId { get; set; } = null!;

    public string KeyName { get; set; } = null!;

    public string CreateId { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
