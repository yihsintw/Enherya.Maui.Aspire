using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class MenuApplication
{
    public int Id { get; set; }

    public int ParentId { get; set; }

    public string DisplayName { get; set; } = null!;

    public int VisibleIndex { get; set; }

    public string? ExeFilePath { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsNew { get; set; }

    public string KeyWords { get; set; } = null!;

    public string? Description { get; set; }

    public string? CsFilePath { get; set; }

    public string? VbFilePath { get; set; }

    public string? AppCode { get; set; }

    public bool IsVisible { get; set; }

    public virtual MenuSubCategory Parent { get; set; } = null!;
}
