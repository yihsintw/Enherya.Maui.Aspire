using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerImage
{
    public Guid Pkey { get; set; }

    public string ImgId { get; set; } = null!;

    public string CustId { get; set; } = null!;

    public string? TimeStamp { get; set; }

    public string? OrderNum { get; set; }

    public string? Remarks { get; set; }

    public Guid? PkeyItem { get; set; }

    public string? HealDetailNo { get; set; }

    public bool? IsModel { get; set; }
}
