using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommTransferAmount
{
    public Guid Pkey { get; set; }

    public string CommType { get; set; } = null!;

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public int Amount { get; set; }

    public string CreateName { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? UpdateName { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? Yr { get; set; }

    public int? Mon { get; set; }
}
