using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TreatDocLink
{
    public Guid Pkey { get; set; }

    public string HealDetailNo { get; set; } = null!;

    public string FormNum { get; set; } = null!;

    public string? FormName { get; set; }

    public string? FormType { get; set; }

    public int PkeyDoc { get; set; }

    public int? SortItem { get; set; }
}
