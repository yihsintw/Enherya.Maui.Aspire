using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommManager
{
    public Guid Pkey { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }
}
