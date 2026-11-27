using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SecPosition
{
    public int PositionId { get; set; }

    public string Position { get; set; } = null!;

    public virtual ICollection<SecPositionsApp> SecPositionsApps { get; set; } = new List<SecPositionsApp>();
}
