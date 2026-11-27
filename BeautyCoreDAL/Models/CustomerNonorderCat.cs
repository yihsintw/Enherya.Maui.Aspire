using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class CustomerNonorderCat
{
    public Guid PkeyNonorderCat { get; set; }

    public string? NonorderCat { get; set; }
}
