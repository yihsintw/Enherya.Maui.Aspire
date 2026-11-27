using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class AppointmentNewCustEventType
{
    public Guid Pkey { get; set; }

    public string? EventType { get; set; }
}
