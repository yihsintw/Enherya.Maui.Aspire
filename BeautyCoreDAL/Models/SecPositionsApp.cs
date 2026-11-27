using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SecPositionsApp
{
    public Guid Pkey { get; set; }

    public string? AppCode { get; set; }

    public int? PositionId { get; set; }

    public bool? EnableAccess { get; set; }

    public bool? EnableModify { get; set; }

    public bool? EnableDelete { get; set; }

    public bool? EnableInsert { get; set; }

    public bool? EnablePrint { get; set; }

    public bool? EnableViewall { get; set; }

    public virtual SecApp? AppCodeNavigation { get; set; }

    public virtual SecPosition? Position { get; set; }
}
