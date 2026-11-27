using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommPermission
{
    public Guid Pkey { get; set; }

    public string? EmpId { get; set; }

    public string? AuditEmpId { get; set; }

    public string CreateId { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
