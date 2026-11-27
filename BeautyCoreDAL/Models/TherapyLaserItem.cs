using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyLaserItem
{
    public Guid Pkey { get; set; }

    public Guid? LaserPkey { get; set; }

    public string? HealDetailNo { get; set; }

    public string? Energy { get; set; }

    public string? Response { get; set; }

    public string? Comment { get; set; }

    public string? Doctor { get; set; }

    public string? Operator { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public Guid? AppPkey { get; set; }

    public bool? IsComplete { get; set; }

    public virtual TherapyLaser? LaserPkeyNavigation { get; set; }
}
