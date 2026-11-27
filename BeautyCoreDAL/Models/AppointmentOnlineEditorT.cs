using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class AppointmentOnlineEditorT
{
    public Guid Pkey { get; set; }

    public string? EditorName { get; set; }

    public bool IsDeleted { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }
}
