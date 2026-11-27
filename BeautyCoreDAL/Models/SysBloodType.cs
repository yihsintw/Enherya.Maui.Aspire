using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysBloodType
{
    public string BloodType { get; set; } = null!;

    public int? Item { get; set; }

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
