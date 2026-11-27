using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Sup010
{
    public string SupNo { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public string? CompanyType { get; set; }

    public string? ZipCode { get; set; }

    public string? Address { get; set; }

    public string? Phone1 { get; set; }

    public string? Phone1Ext { get; set; }

    public string? Phone2 { get; set; }

    public string? Phone2Ext { get; set; }

    public string? PhoneFax { get; set; }

    public string? Contact { get; set; }

    public string? ContactPhoneWork { get; set; }

    public string? ContactPhoneWorkExt { get; set; }

    public string? ContactPhoneMobile { get; set; }

    public string? ContactEmail { get; set; }

    public string? Comment { get; set; }

    public string CreateId { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? UpdateId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public Guid? PkeyCompanyType { get; set; }
}
