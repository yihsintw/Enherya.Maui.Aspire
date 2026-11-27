using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyProdcost
{
    public Guid Pkey { get; set; }

    public int AccYear { get; set; }

    public int AccMonth { get; set; }

    public string ProdNo { get; set; } = null!;

    public int? OperateCost { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }
}
