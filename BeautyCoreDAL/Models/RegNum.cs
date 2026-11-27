using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RegNum
{
    public int NextNum { get; set; }

    public DateOnly CreateDate { get; set; }
}
