using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class VOrderPayment
{
    public DateOnly? OrderDate { get; set; }

    public string OrderNum { get; set; } = null!;

    public string CustId { get; set; } = null!;

    public string? CustName { get; set; }

    public int? SalePrice { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public int? Payment { get; set; }

    public string? PaymentType { get; set; }

    public string? PaymentTypeDescr { get; set; }

    public string CreateId { get; set; } = null!;

    public string? CreateUser { get; set; }

    public bool SecretGarden { get; set; }
}
