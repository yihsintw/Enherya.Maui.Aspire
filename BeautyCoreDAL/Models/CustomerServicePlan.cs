using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerServicePlan
{
    public Guid Pkey { get; set; }

    public string EmpId { get; set; } = null!;

    public string? EmpName { get; set; }

    public DateTime ServiceDateTime { get; set; }

    public DateOnly? ServiceDate { get; set; }

    public string? ServiceTime { get; set; }

    public string CustId { get; set; } = null!;

    public string? CustName { get; set; }

    public string ServicePurpose { get; set; } = null!;

    public string? ItemNo { get; set; }

    public string? ItemName { get; set; }

    public string? DoctorId { get; set; }

    public string? DoctorName { get; set; }

    public bool CheckIn { get; set; }

    public string? Comment { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
