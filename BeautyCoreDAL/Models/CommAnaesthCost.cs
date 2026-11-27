using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommAnaesthCost
{
    public Guid Pkey { get; set; }

    public double? Hour { get; set; }

    public int? AnaesthCost { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }
}
