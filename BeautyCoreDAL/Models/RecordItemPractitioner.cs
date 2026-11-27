using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RecordItemPractitioner
{
    public Guid PractitionerItemId { get; set; }

    public int RecordItemId { get; set; }

    public string PractitionerId { get; set; } = null!;

    public string PractitionerName { get; set; } = null!;

    public string CreateUser { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public virtual RecordItem RecordItem { get; set; } = null!;
}
