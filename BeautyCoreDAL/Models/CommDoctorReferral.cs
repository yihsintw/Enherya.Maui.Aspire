using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CommDoctorReferral
{
    public int RecordId { get; set; }

    public string OrderNum { get; set; } = null!;

    public Guid PkeyItem { get; set; }

    public string? HealItemNo { get; set; }

    public string? HealDetailNo { get; set; }

    public string? FullName { get; set; }

    public int? Referral { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UpdateUser { get; set; }

    public DateTime? UpdateDate { get; set; }
}
