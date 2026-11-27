using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RecordItemDoctor
{
    public Guid DoctorItemId { get; set; }

    public int RecordItemId { get; set; }

    public string DoctorId { get; set; } = null!;

    public string DoctorName { get; set; } = null!;

    public string CreateUser { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public virtual RecordItem RecordItem { get; set; } = null!;
}
