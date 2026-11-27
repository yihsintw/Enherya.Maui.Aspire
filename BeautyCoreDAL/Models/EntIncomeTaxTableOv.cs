using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class EntIncomeTaxTableOv
{
    public Guid Skey { get; set; }

    public Guid Vkey { get; set; }

    public Guid Pkey { get; set; }

    public int? TaxYear { get; set; }

    public int? TaxMonth { get; set; }

    public int? IncomeBottom { get; set; }

    public int? IncomeTop { get; set; }

    public int? Dependent0 { get; set; }

    public int? Dependent1 { get; set; }

    public int? Dependent2 { get; set; }

    public int? Dependent3 { get; set; }

    public int? Dependent4 { get; set; }

    public int? Dependent5 { get; set; }

    public int? Dependent6 { get; set; }

    public int? Dependent7 { get; set; }

    public int? Dependent8 { get; set; }

    public int? Dependent9 { get; set; }

    public int? Dependent10 { get; set; }

    public int? Dependent11 { get; set; }

    public DateTime UpdateDate { get; set; }

    public string UpdateUser { get; set; } = null!;
}
