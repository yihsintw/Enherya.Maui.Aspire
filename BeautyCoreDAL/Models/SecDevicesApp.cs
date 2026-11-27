using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SecDevicesApp
{
    public string AppCode { get; set; } = null!;

    public string DeviceName { get; set; } = null!;

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
