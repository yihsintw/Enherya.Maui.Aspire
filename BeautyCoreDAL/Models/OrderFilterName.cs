using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrderFilterName
{
    public Guid FilterNameId { get; set; }

    public string FilterName { get; set; } = null!;

    public string? FilterDescription { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? UpdateUser { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? ActionUser { get; set; }

    public DateTime? ActionDate { get; set; }

    public virtual ICollection<OrderFilterCustCustId> OrderFilterCustCustIds { get; set; } = new List<OrderFilterCustCustId>();

    public virtual ICollection<OrderFilterCustHealItem> OrderFilterCustHealItems { get; set; } = new List<OrderFilterCustHealItem>();

    public virtual ICollection<OrderFilterCustPaymentType> OrderFilterCustPaymentTypes { get; set; } = new List<OrderFilterCustPaymentType>();

    public virtual ICollection<OrderFilterCustReceipt> OrderFilterCustReceipts { get; set; } = new List<OrderFilterCustReceipt>();

    public virtual ICollection<OrderFilterExCash> OrderFilterExCashes { get; set; } = new List<OrderFilterExCash>();

    public virtual ICollection<OrderFilterException> OrderFilterExceptions { get; set; } = new List<OrderFilterException>();

    public virtual ICollection<OrderFilterHealItem> OrderFilterHealItems { get; set; } = new List<OrderFilterHealItem>();

    public virtual ICollection<OrderFilterOrderNumber> OrderFilterOrderNumbers { get; set; } = new List<OrderFilterOrderNumber>();

    public virtual ICollection<OrderFilterPaymentType> OrderFilterPaymentTypes { get; set; } = new List<OrderFilterPaymentType>();

    public virtual ICollection<OrderFilterReceipt> OrderFilterReceipts { get; set; } = new List<OrderFilterReceipt>();
}
