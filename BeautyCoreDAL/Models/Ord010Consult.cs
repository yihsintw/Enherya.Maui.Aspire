using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Ord010Consult
{
    public Guid Pkey { get; set; }

    public string? OrderNum { get; set; }

    public string? HealDetailNo { get; set; }

    public string? CustId { get; set; }

    public string? ConsultContent { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }
}
