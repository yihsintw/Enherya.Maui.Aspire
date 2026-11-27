using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ImgPropVal
{
    public int TocId { get; set; }

    public string PropName { get; set; } = null!;

    public string? StrVal { get; set; }

    public int? IntVal { get; set; }

    public DateTime? DateVal { get; set; }

    public bool? BitVal { get; set; }

    public virtual ImgToc Toc { get; set; } = null!;
}
