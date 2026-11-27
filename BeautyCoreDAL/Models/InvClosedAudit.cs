using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class InvClosedAudit
{
    public Guid Pkey { get; set; }

    public int Yr { get; set; }

    public int Mon { get; set; }

    public string ProdNo { get; set; } = null!;

    public string ProdName { get; set; } = null!;

    public int? QtyTemp { get; set; }

    public int? QtyAudit { get; set; }
}
