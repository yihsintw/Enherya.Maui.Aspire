using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class VRptOrderAgreement
{
    public Guid Pkey { get; set; }

    public string OrderNum { get; set; } = null!;

    public string CustId { get; set; } = null!;

    public bool PhotoshotCompare { get; set; }

    public bool PhoneAfterservice { get; set; }

    public string? CommentNoservice { get; set; }

    public int? PayableAmount { get; set; }

    public string? Memo { get; set; }

    public string CreateId { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public bool? IsPaidoff { get; set; }

    public bool? IsClosed { get; set; }

    public string? CustName { get; set; }
}
