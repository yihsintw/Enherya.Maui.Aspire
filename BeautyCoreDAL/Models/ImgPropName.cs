using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ImgPropName
{
    public string PropName { get; set; } = null!;

    public string PropType { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public int? LineItem { get; set; }

    public virtual ImgPropType PropTypeNavigation { get; set; } = null!;
}
