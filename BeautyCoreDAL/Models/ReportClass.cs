using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ReportClass
{
    public Guid Pkey { get; set; }

    public int Classid { get; set; }

    public string RootName { get; set; } = null!;

    public string TherapyClass { get; set; } = null!;
}
