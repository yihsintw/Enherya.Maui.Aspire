using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class InvOrderclaim
{
    public int ClaimNo { get; set; }

    public string? OrderNum { get; set; }

    public string? CustName { get; set; }

    public Guid? PkeyOrditem { get; set; }

    public string? ProdNo { get; set; }

    public string? ProdName { get; set; }

    public string? ProdSpec { get; set; }

    public string? ProdUnit { get; set; }

    public int? QtySale { get; set; }

    public int? QtyClaim { get; set; }

    public string? CreateName { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? ClaimName { get; set; }

    public bool IsVerified { get; set; }

    public string? VerifiedName { get; set; }

    public DateTime? VerifiedDate { get; set; }

    public string? CreateId { get; set; }

    public string? ClaimId { get; set; }
}
