using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Empp010
{
    /// <summary>
    /// 使用者帳號
    /// </summary>
    public string EmpId { get; set; } = null!;

    /// <summary>
    /// 使用者姓名
    /// </summary>
    public string? EmpName { get; set; }

    /// <summary>
    /// 密碼
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// 權限等級
    /// </summary>
    public int? PriorityId { get; set; }

    /// <summary>
    /// 電子信箱
    /// </summary>
    public string? Email { get; set; }

    public string? AreacodeMobile { get; set; }

    public string? PhoneMobile { get; set; }

    public string? AreacodeHome { get; set; }

    public string? PhoneHome { get; set; }

    public string? ZipCodeCurrent { get; set; }

    public string? AddressCurrent { get; set; }

    public string? ZipCodePermanent { get; set; }

    public string? AddressPermanent { get; set; }

    public DateOnly? Birthday { get; set; }

    public string? ContactEmergent { get; set; }

    public string? AreacodeContact { get; set; }

    public string? PhoneContactEmergent { get; set; }

    public string? Memo { get; set; }

    public string? ImgId { get; set; }

    public string? CreateId { get; set; }

    public DateTime CreateDate { get; set; }

    public string? UpdateId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? EmpCode { get; set; }

    public string? BossId { get; set; }

    public int? Salary { get; set; }

    public bool AccountDisabled { get; set; }

    public bool ExcludeGroupPerformance { get; set; }

    public bool TemporaryUse { get; set; }

    public string? CompanyName { get; set; }

    public int? HealthcarePremium { get; set; }

    public double? IncomeFileRatio { get; set; }

    public double? IncomeTaxWithheldRatio { get; set; }

    public double? HealthInsuranceWithheldRatio { get; set; }

    public string? IncomeTaxType { get; set; }

    public string? PremiumType { get; set; }

    public int? GuaranteeSalary { get; set; }

    public double? BonusRatio { get; set; }

    public virtual ICollection<SecUsersApp> SecUsersApps { get; set; } = new List<SecUsersApp>();
}
