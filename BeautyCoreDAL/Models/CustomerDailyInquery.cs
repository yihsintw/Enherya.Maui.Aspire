using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerDailyInquery
{
    public Guid InqueryKey { get; set; }

    public DateOnly InqueryDate { get; set; }

    public string SourceName { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public int? TotalCustomer { get; set; }

    public string EmpId { get; set; } = null!;

    public string EmpName { get; set; } = null!;

    public DateTime UpdateDate { get; set; }

    public string? EditorName { get; set; }

    public virtual ICollection<CustomerDailyInqueryArea> CustomerDailyInqueryAreas { get; set; } = new List<CustomerDailyInqueryArea>();

    public virtual ICollection<CustomerDistribution> CustomerDistributions { get; set; } = new List<CustomerDistribution>();
}
