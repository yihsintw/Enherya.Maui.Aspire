using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SecSalaryClass
{
    public Guid Pkey { get; set; }

    public string? Position { get; set; }

    public string? ClassName { get; set; }
}
