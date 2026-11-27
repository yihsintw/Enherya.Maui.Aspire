using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysInsuranceMethod
{
    public string InsuranceType { get; set; } = null!;

    public string? InsuranceName { get; set; }
}
