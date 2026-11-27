using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommGroupSpecialMember
{
    public Guid PkeySpecialMember { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public string? Position { get; set; }
}
