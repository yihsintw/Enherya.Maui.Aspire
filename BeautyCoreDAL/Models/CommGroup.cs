using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommGroup
{
    public Guid PkeyGroup { get; set; }

    public string GroupName { get; set; } = null!;

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public virtual ICollection<CommGroupMember> CommGroupMembers { get; set; } = new List<CommGroupMember>();
}
