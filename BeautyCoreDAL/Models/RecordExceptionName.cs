using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RecordExceptionName
{
    public string ExceptName { get; set; } = null!;

    public string ExceptDescr { get; set; } = null!;

    public bool IsEnabled { get; set; }
}
