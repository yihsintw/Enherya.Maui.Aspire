using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class TherapyNursingItem
{
    public Guid Pkey { get; set; }

    public Guid? NursingPkey { get; set; }

    public string? HealDetailNo { get; set; }

    public string? TherapyProc { get; set; }

    public string? Comment { get; set; }

    public string? Doctor { get; set; }

    public string? Operator { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? Response { get; set; }

    public virtual TherapyNursing? NursingPkeyNavigation { get; set; }
}
