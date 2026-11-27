using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class QueueTimeiInv
{
    public Guid Pkey { get; set; }

    public string PosNo { get; set; } = null!;

    public Guid PosItemPkey { get; set; }

    public Guid? PkeyRecItems { get; set; }

    public Guid? PkeyInv { get; set; }

    public Guid? PkeyTimeiInv { get; set; }

    public int CompanyId { get; set; }

    public string ProdNo { get; set; } = null!;

    public int Qty { get; set; }

    public string? CreateId { get; set; }

    public DateTime CreateDate { get; set; }

    public bool IsInserted { get; set; }

    public bool IsUpdated { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? InsertedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public DateTime? DeletedDate { get; set; }

    public bool IsComplete { get; set; }

    public DateTime? CompleteDate { get; set; }
}
