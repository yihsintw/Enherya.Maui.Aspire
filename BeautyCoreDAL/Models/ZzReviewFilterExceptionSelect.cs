using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ZzReviewFilterExceptionSelect
{
    public Guid PkeySelect { get; set; }

    public Guid Pkey { get; set; }

    public string? PaymentDate { get; set; }

    public string? OrderNum { get; set; }

    public int? Amount { get; set; }

    public string? CustName { get; set; }

    public Guid? Bkey { get; set; }

    public string? UserName { get; set; }

    public DateTime? ImportDate { get; set; }
}
