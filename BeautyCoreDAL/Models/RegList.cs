using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RegList
{
    public DateOnly RegDate { get; set; }

    public string RegId { get; set; } = null!;

    public string? EmpId { get; set; }

    public string? CustId { get; set; }

    public string? RegType { get; set; }

    public DateTime? StartDateTime { get; set; }

    public DateTime? EndDateTime { get; set; }

    public bool SignIn { get; set; }

    public string? CreateId { get; set; }

    public DateTime CreateDate { get; set; }

    public string? UpdateId { get; set; }

    public DateTime? UpdateDate { get; set; }
}
