using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerConsult
{
    public Guid Pkey { get; set; }

    public string? CustId { get; set; }

    public string? Subject { get; set; }

    public string? Comment { get; set; }

    public DateTime CreateDate { get; set; }
}
