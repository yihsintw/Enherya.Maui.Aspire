using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class SysAutoLogoutException
{
    public string CompName { get; set; } = null!;

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
