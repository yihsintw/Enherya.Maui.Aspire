using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Facility
{
    public int FacilityId { get; set; }

    public string? FacilityName { get; set; }

    public string? Description { get; set; }
}
