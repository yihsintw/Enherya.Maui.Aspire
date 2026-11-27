using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BeautyCoreDAL.Models;

public partial class SecEmpInPosition
{
    
    public string EmpId { get; set; } = null!;
    
    public int PositionId { get; set; }

    public virtual SecPosition Position { get; set; } = null!;
}
