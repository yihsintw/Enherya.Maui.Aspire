using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class PractitionerService
{
    public Guid Pkey { get; set; }

    public string? ServiceName { get; set; }

    public string? Unit { get; set; }

    public int? UnitPrice { get; set; }

    public bool IsDeleted { get; set; }

    public int? PositionId { get; set; }
}
