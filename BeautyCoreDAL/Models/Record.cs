using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Record
{
    public int RecordId { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UpdateUser { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UseUnit { get; set; }

    public double? TotalUseQty { get; set; }

    public bool IsReviewed { get; set; }

    public string? OrderNum { get; set; }

    public virtual ICollection<RecordItem> RecordItems { get; set; } = new List<RecordItem>();

    public virtual ICollection<RecordOrderItem> RecordOrderItems { get; set; } = new List<RecordOrderItem>();
}
