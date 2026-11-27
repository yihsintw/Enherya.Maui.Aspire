using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class EntCompany
{
    public Guid CompanyPkey { get; set; }

    public string CompanyName { get; set; } = null!;

    public int SortBy { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? CompanyShortName { get; set; }

    public string? InvoiceNum { get; set; }
}
