using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommTransferOrder
{
    public int Yr { get; set; }

    public int Mon { get; set; }

    public string OrderNum { get; set; } = null!;

    public DateOnly PaymentDate { get; set; }

    public int? Payment { get; set; }

    public string? EmpId { get; set; }

    public string EmpName { get; set; } = null!;

    public int? Amount { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }

    public bool Paidoff { get; set; }
}
