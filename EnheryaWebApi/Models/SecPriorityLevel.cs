using System;
using System.Collections.Generic;

namespace EnheryaWebApi.Models;

public partial class SecPriorityLevel
{
    public int PriorityId { get; set; }

    public string? PriorityName { get; set; }

    public bool? AllowRead { get; set; }

    public bool? AllowWrite { get; set; }

    public bool? AllowAccessAdmin { get; set; }
}
