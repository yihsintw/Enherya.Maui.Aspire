using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RecordItemNurse
{
    public Guid NurseItemId { get; set; }

    public int RecordItemId { get; set; }

    public string NurserId { get; set; } = null!;

    public string NurseName { get; set; } = null!;

    public string CreateUser { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public virtual RecordItem RecordItem { get; set; } = null!;
}
