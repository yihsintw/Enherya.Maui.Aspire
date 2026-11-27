using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommDoctorActualExpense
{
    public int CommYear { get; set; }

    public int CommMonth { get; set; }

    public string EmpId { get; set; } = null!;

    public string? EmpName { get; set; }

    public int? ActualExpense { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
