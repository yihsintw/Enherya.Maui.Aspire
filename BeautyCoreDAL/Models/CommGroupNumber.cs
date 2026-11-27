using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommGroupNumber
{
    public int GroupNum { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? CreateUser { get; set; }

    public virtual ICollection<CommGroupNumberRatio> CommGroupNumberRatios { get; set; } = new List<CommGroupNumberRatio>();
}
