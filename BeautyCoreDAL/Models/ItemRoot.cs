using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ItemRoot
{
    public Guid PkeyRoot { get; set; }

    public string? ItemName { get; set; }

    public string? Description { get; set; }

    public string? ItemType { get; set; }

    public DateTime CreateDate { get; set; }

    public string? Prefix { get; set; }

    public int NextNum { get; set; }

    public bool Deleted { get; set; }
}
