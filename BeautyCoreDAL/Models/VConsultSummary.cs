using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class VConsultSummary
{
    public string OrderNum { get; set; } = null!;

    public string? HealDetailNo { get; set; }

    public int CountConsult { get; set; }
}
