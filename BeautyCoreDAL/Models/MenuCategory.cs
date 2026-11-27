using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class MenuCategory
{
    public int Id { get; set; }

    public string? DisplayName { get; set; }

    public int VisibleIndex { get; set; }

    public string? Description { get; set; }

    public bool IsVisible { get; set; }

    public virtual ICollection<MenuSubCategory> MenuSubCategories { get; set; } = new List<MenuSubCategory>();
}
