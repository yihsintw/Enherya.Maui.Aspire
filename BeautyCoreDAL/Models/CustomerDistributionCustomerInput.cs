using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerDistributionCustomerInput
{
    public Guid Pkey { get; set; }

    public Guid TokenId { get; set; }

    public int? CompanyId { get; set; }

    public string? CustId { get; set; }

    public string? CustName { get; set; }

    public string? CustomerCreateId { get; set; }

    public string? CustomerCreateUser { get; set; }

    public DateTime? CustomerCreateDate { get; set; }

    public string? EditorName { get; set; }

    public string? OrderNum { get; set; }

    public DateTime? OrderDate { get; set; }

    public int? SalePrice { get; set; }

    public int? Payment { get; set; }

    public string? OrderCreateId { get; set; }

    public string? OrderCreateUser { get; set; }

    public DateOnly? Birthday { get; set; }

    public string? Phone { get; set; }
}
