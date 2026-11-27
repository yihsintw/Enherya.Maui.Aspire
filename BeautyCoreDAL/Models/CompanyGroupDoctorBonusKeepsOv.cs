using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CompanyGroupDoctorBonusKeepsOv
{
    public Guid Skey { get; set; }

    public Guid Vkey { get; set; }

    public Guid Pkey { get; set; }

    public int? ReportYear { get; set; }

    public int? ReportMonth { get; set; }

    public int? CompanyId { get; set; }

    public string? EmpName { get; set; }

    public int? OtherAdd { get; set; }

    public int? PaidClinicFee { get; set; }

    public int? OtherSubstract { get; set; }

    public string? EmpId { get; set; }
}
