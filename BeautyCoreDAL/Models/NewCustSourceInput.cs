using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class NewCustSourceInput
{
    public Guid Pkey { get; set; }

    public int Yr { get; set; }

    public int Mon { get; set; }

    public string SourceFrom { get; set; } = null!;

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public DateOnly? InputDate { get; set; }

    public string? CustId { get; set; }

    public string? CustName { get; set; }

    public string? ConsultContent { get; set; }

    public string? PhoneMobile { get; set; }
}
