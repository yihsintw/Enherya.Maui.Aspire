using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class MenuSubCategory
{
    public int Id { get; set; }

    public int ParentId { get; set; }

    public string? DisplayName { get; set; }

    public int VisibleIndex { get; set; }

    public bool ContainsFeaturedSamples { get; set; }

    public string? Description { get; set; }

    public bool IsVisible { get; set; }

    public virtual ICollection<MenuApplication> MenuApplications { get; set; } = new List<MenuApplication>();

    public virtual MenuCategory Parent { get; set; } = null!;
}
