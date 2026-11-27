using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysMedType
{
    public Guid Pkey { get; set; }

    public string? MedType { get; set; }

    public string? Description { get; set; }
}
