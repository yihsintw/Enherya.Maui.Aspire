using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Ord010Referral
{
    public string OrderNum { get; set; } = null!;

    public string? ReferralId { get; set; }

    public string? ReferralName { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public double ReferralRate { get; set; }

    public int? EligibleCondition { get; set; }

    public int? IssueYear { get; set; }

    public int? IssueMonth { get; set; }

    public DateOnly? IssueDate { get; set; }

    public bool IsIssued { get; set; }

    public bool InitReferral { get; set; }

    public bool IsComplained { get; set; }

    public DateTime? ComplainedDate { get; set; }
}
