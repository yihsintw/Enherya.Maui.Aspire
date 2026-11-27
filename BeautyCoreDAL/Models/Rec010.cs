using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Rec010
{
    public string RecNo { get; set; } = null!;

    public string? SupNo { get; set; }

    public DateTime RecDate { get; set; }

    public string ReceiverId { get; set; } = null!;

    public string? Comment { get; set; }

    public string CreateId { get; set; } = null!;

    public DateTime? CreateDate { get; set; }

    public bool IsClosed { get; set; }
}
