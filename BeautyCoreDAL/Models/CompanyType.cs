using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyType
{
    public Guid PkeyCompanyType { get; set; }

    public string CompanyType1 { get; set; } = null!;
}
