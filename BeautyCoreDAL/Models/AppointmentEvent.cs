using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class AppointmentEvent
{
    public Guid Pkey { get; set; }

    public string? EventName { get; set; }

    public int? ItemNum { get; set; }
}
