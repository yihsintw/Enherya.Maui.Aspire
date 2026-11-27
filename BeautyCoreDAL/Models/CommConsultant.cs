using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommConsultant
{
    public Guid Pkey { get; set; }

    public string EmpId { get; set; } = null!;

    public string EmpName { get; set; } = null!;

    public double Perc { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
