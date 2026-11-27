using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class MedEdu
{
    public int Id { get; set; }

    public DateOnly? ExecDate { get; set; }

    public string? CustId { get; set; }

    public string? CustName { get; set; }

    public string? HealDetailNo { get; set; }

    public string? ItemName { get; set; }

    public string? DocId { get; set; }

    public string? DocName { get; set; }

    public string? DocId2 { get; set; }

    public string? DocName2 { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }
}
