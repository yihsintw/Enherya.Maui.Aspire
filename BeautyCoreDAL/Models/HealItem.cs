using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class HealItem
{
    public string HealItemNo { get; set; } = null!;

    public string? HealNo { get; set; }

    public string? ItemName { get; set; }

    public string? Description { get; set; }

    public string? Instruction { get; set; }

    public string? ImgId { get; set; }

    public string? TherapyClass { get; set; }

    public int? CommCost { get; set; }

    public double? CommTsfFirst { get; set; }

    public double? CommTsfNext { get; set; }

    public int? AnesthesiaCost { get; set; }

    public bool? IsDeleted { get; set; }

    public virtual ICollection<HealDetail> HealDetails { get; set; } = new List<HealDetail>();

    public virtual HealMaster? HealNoNavigation { get; set; }
}
