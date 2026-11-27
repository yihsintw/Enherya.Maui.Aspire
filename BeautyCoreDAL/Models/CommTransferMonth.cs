using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommTransferMonth
{
    public int Yr { get; set; }

    public int Mon { get; set; }

    public string? CreateName { get; set; }

    public DateTime? CreateDate { get; set; }

    public bool Enabled { get; set; }
}
