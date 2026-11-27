using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyLaser
{
    public Guid Pkey { get; set; }

    public int? Classes { get; set; }

    public bool? LaserReact { get; set; }

    public string? CommentReact { get; set; }

    public bool? SunExpose { get; set; }

    public int? SkinLevel { get; set; }

    public bool? OtherDiseases { get; set; }

    public string? CommentDisease { get; set; }

    public bool? OtherTherapy { get; set; }

    public string? CommentTherapy { get; set; }

    public string? SkinType { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? Comment { get; set; }

    public string? TherapyClass { get; set; }

    public virtual Ord010Item PkeyNavigation { get; set; } = null!;

    public virtual ICollection<TherapyLaserItem> TherapyLaserItems { get; set; } = new List<TherapyLaserItem>();
}
