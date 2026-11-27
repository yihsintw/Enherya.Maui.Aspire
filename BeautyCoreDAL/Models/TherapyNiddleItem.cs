using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyNiddleItem
{
    public Guid Pkey { get; set; }

    public Guid? NiddlePkey { get; set; }

    public string? HealDetailNo { get; set; }

    public string? Prescription { get; set; }

    public string? Comment { get; set; }

    public string? Doctor { get; set; }

    public string? Operator { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? Response { get; set; }

    public Guid? AppPkey { get; set; }

    public bool? IsComplete { get; set; }

    public virtual TherapyNiddle? NiddlePkeyNavigation { get; set; }
}
