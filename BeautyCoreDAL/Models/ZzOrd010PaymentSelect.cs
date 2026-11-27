using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ZzOrd010PaymentSelect
{
    public Guid PkeySelect { get; set; }

    public Guid Pkey { get; set; }

    public string? OrderNum { get; set; }

    public string? PaymentType { get; set; }

    public int? Amount { get; set; }

    public string? CreateId { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? PaymentDate { get; set; }
}
