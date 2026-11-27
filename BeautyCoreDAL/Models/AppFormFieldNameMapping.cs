using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class AppFormFieldNameMapping
{
    public string AppFieldName { get; set; } = null!;

    public string FormFieldName { get; set; } = null!;

    public bool IsDisabled { get; set; }
}
