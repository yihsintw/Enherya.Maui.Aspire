using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class InvClosedDate
{
    public Guid PkeyClosedDate { get; set; }

    public DateTime? ClosedDate { get; set; }

    public int? Yr { get; set; }

    public int? Mon { get; set; }

    public DateTime? UpdateDate { get; set; }

    public DateOnly? AuditDate { get; set; }

    public DateTime? TempsaveDate { get; set; }

    public string? AuditUser { get; set; }

    public virtual ICollection<InvClosed> InvCloseds { get; set; } = new List<InvClosed>();
}
