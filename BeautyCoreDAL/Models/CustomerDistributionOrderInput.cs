using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerDistributionOrderInput
{
    public Guid Pkey { get; set; }

    public Guid? SearchKey { get; set; }

    public string? OrderNum { get; set; }

    public DateOnly? OrderDate { get; set; }

    public int? SalePrice { get; set; }

    public int? Payment { get; set; }

    public string? CustId { get; set; }

    public string? CustName { get; set; }

    public string? EditorName { get; set; }

    public string? CreateName { get; set; }

    public string? CreateId { get; set; }

    public DateTime SearchDate { get; set; }

    public int? CompanyId { get; set; }

    public DateOnly? CustCreateDate { get; set; }
}
