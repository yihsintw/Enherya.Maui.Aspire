using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ImgPropType
{
    public string PropType { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<ImgPropName> ImgPropNames { get; set; } = new List<ImgPropName>();
}
