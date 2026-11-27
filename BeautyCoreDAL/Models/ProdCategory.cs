using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ProdCategory
{
    public Guid PkeyCat { get; set; }

    public string ProdCat { get; set; } = null!;

    public bool Deleted { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual ICollection<Prod010> Prod010s { get; set; } = new List<Prod010>();
}
