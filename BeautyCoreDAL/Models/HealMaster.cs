using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class HealMaster
{
    public string HealNo { get; set; } = null!;

    public string? ItemName { get; set; }

    public string? Description { get; set; }

    public string? Instruction { get; set; }

    public string? ImgId { get; set; }

    public string? RootName { get; set; }

    public Guid? PkeyRoot { get; set; }

    public string? LogType { get; set; }

    public bool? IsDeleted { get; set; }

    /// <summary>
    /// 活動套組
    /// </summary>
    public bool EventCombo { get; set; }

    public bool BusinessBonus { get; set; }

    public virtual ICollection<HealItem> HealItems { get; set; } = new List<HealItem>();
}
