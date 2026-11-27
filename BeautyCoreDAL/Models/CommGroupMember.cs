using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommGroupMember
{
    public Guid PkeyMember { get; set; }

    public Guid PkeyGroup { get; set; }

    public string EmpId { get; set; } = null!;

    public string EmpName { get; set; } = null!;

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public virtual CommGroup PkeyGroupNavigation { get; set; } = null!;
}
