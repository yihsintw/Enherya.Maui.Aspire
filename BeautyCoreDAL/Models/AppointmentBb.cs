using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class AppointmentBb
{
    public Guid Pkey { get; set; }

    public string? Comment { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public Guid? PkeyApp { get; set; }

    public string? SentFrom { get; set; }

    public bool SentToTaipei { get; set; }

    public bool SentToKaohsiung { get; set; }

    public bool SentToTainan { get; set; }
}
