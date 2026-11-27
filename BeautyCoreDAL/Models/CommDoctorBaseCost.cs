using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommDoctorBaseCost
{
    public int CommYear { get; set; }

    public int CommMonth { get; set; }

    public string EmpId { get; set; } = null!;

    public string? EmpName { get; set; }

    public bool? IsSurgeryDoctor { get; set; }

    public int? ClinicCost { get; set; }

    public int? TravelExpense { get; set; }

    public int? OtherExpense { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public double? ExpenseShare { get; set; }
}
