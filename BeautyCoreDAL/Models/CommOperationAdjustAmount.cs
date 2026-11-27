using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommOperationAdjustAmount
{
    public Guid Pkey { get; set; }

    public int? Yr { get; set; }

    public int? Mon { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public string? OrderNum { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public int? PaymentAmount { get; set; }

    public int? OpAdjAmount { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }
}
