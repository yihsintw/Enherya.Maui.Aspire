using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyNiddle
{
    public Guid Pkey { get; set; }

    public int? Classes { get; set; }

    public string? Comment { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? TherapyClass { get; set; }

    public virtual Ord010Item PkeyNavigation { get; set; } = null!;

    public virtual ICollection<TherapyNiddleItem> TherapyNiddleItems { get; set; } = new List<TherapyNiddleItem>();
}
