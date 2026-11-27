using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyOperateComment
{
    public Guid Pkey { get; set; }

    public Guid? PkeyOperate { get; set; }

    public string? Comment { get; set; }

    public string? CreateId { get; set; }

    public DateTime CreateDate { get; set; }
}
