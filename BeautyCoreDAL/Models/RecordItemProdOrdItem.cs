using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RecordItemProdOrdItem
{
    public Guid Pkey { get; set; }

    /// <summary>
    /// 使用耗材成本
    /// </summary>
    public Guid PkeyRecordItemProd { get; set; }

    /// <summary>
    /// 指定的組合療程項目
    /// </summary>
    public Guid RecordItemId { get; set; }

    public string CreateUser { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public virtual RecordItemProd PkeyRecordItemProdNavigation { get; set; } = null!;
}
