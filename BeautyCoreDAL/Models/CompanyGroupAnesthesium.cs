using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupAnesthesium
{
    public Guid Pkey { get; set; }

    public int ReportYear { get; set; }

    public int ReportMonth { get; set; }

    public int? CompanyId { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public DateOnly? ExecuteDate { get; set; }

    public string? CustName { get; set; }

    public string? OrderNum { get; set; }

    public string? ItemName { get; set; }

    public int? AnesthesiaFee { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
