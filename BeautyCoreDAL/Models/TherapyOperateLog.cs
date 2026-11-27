using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyOperateLog
{
    public Guid Pkey { get; set; }

    public Guid? PkeyOperate { get; set; }

    public DateOnly? OperateDate { get; set; }

    public string? OperateItem { get; set; }

    public string? OperateDescription { get; set; }

    public int? OperateStartHour { get; set; }

    public int? OperateStartMinute { get; set; }

    public int? OperateEndHour { get; set; }

    public int? OperateEndMinute { get; set; }

    public string? Doctor { get; set; }

    public string? Nurse { get; set; }
}
