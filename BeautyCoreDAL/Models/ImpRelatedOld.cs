using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ImpRelatedOld
{
    public string? NewCode { get; set; }

    public string? OldCode { get; set; }

    public string? 分類 { get; set; }

    public string? 療程項目代碼 { get; set; }

    public string? 療程細項代碼 { get; set; }

    public string? 療程部位 { get; set; }

    public string? 療程項目 { get; set; }
}
