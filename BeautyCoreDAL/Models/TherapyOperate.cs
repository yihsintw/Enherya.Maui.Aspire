using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyOperate
{
    public Guid Pkey { get; set; }

    public int? Classes { get; set; }

    public string? CreateId { get; set; }

    public DateTime CreateDate { get; set; }

    public Guid? AppPkey { get; set; }
}
