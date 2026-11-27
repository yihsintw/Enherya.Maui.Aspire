using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysBank
{
    public Guid Pkey { get; set; }

    public string? BankName { get; set; }

    public string? RouteNum { get; set; }

    public string? BankAccount { get; set; }

    public string? AccountName { get; set; }
}
