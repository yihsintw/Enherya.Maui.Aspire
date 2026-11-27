using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ReviewFilterImport
{
    public Guid Pkey { get; set; }

    public string? PaymentDate { get; set; }

    public string? OrderNum { get; set; }

    public string? Amount { get; set; }

    public string? CustName { get; set; }

    public string? Action { get; set; }

    public bool? NotMatched { get; set; }

    public Guid Bkey { get; set; }

    public int RowNum { get; set; }

    public string? Comment { get; set; }
}
