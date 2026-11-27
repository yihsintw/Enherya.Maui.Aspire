using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

/// <summary>
/// 客戶基本資料
/// </summary>
public partial class Customer
{
    /// <summary>
    /// 客戶代碼
    /// </summary>
    public string CustId { get; set; } = null!;

    /// <summary>
    /// 客戶分類
    /// </summary>
    public string? CustCatName { get; set; }

    /// <summary>
    /// 客戶姓名
    /// </summary>
    public string? CustName { get; set; }

    /// <summary>
    /// 家裡電話
    /// </summary>
    public string? PhoneHome { get; set; }

    /// <summary>
    /// 公司電話
    /// </summary>
    public string? PhoneWork { get; set; }

    /// <summary>
    /// 手機
    /// </summary>
    public string? PhoneMobile { get; set; }

    public string? Email { get; set; }

    /// <summary>
    /// 生日
    /// </summary>
    public DateOnly? Birthday { get; set; }

    /// <summary>
    /// 郵遞區號
    /// </summary>
    public string? ZipCode { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 身份證
    /// </summary>
    public string? NationalId { get; set; }

    /// <summary>
    /// 介紹人
    /// </summary>
    public string? Referee { get; set; }

    /// <summary>
    /// 介紹人客戶代碼
    /// </summary>
    public string? RefereeCustId { get; set; }

    /// <summary>
    /// 性別
    /// </summary>
    public string? Sex { get; set; }

    /// <summary>
    /// 初診日期
    /// </summary>
    public DateOnly? InitTreatmentDate { get; set; }

    /// <summary>
    /// 身高
    /// </summary>
    public decimal? Height { get; set; }

    /// <summary>
    /// 體重
    /// </summary>
    public decimal? Weight { get; set; }

    /// <summary>
    /// 血型
    /// </summary>
    public string? BloodType { get; set; }

    /// <summary>
    /// 藥物過敏?
    /// </summary>
    public bool? MedAllergic { get; set; }

    /// <summary>
    /// 過敏的藥物種類?
    /// </summary>
    public string? AllergicMedicines { get; set; }

    /// <summary>
    /// 有無服用抗焦慮藥物
    /// </summary>
    public bool? ServeAnxiousMed { get; set; }

    /// <summary>
    /// 婚姻狀況
    /// </summary>
    public string? MaritalStatus { get; set; }

    /// <summary>
    /// 小孩數(男)
    /// </summary>
    public int? ChildrenBoy { get; set; }

    /// <summary>
    /// 小孩數(女)
    /// </summary>
    public int? ChildrenGirl { get; set; }

    public string? InsuranceType { get; set; }

    public bool? PpDisability { get; set; }

    public DateOnly? PpDisabilityExpire { get; set; }

    public bool? PpVeteran { get; set; }

    public bool? PpFuInsurance { get; set; }

    public string? Remark { get; set; }

    public string? ImgId { get; set; }

    public string? CreateId { get; set; }

    public DateTime CreateDate { get; set; }

    public string? UpdateId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? CustAlias { get; set; }

    public string? CatCode { get; set; }

    public string? SourceFrom { get; set; }

    public string? ReasonAbsent { get; set; }

    public string? SourceFromOther { get; set; }

    public int? SleepHour { get; set; }

    public string? SleepStatus { get; set; }

    public int? McDays { get; set; }

    public DateOnly? McLastDate { get; set; }

    public string? BowelMovement { get; set; }

    public string? Urinate { get; set; }

    public bool? SkinDisease1 { get; set; }

    public bool? SkinDisease2 { get; set; }

    public bool? SkinDisease3 { get; set; }

    public bool? SkinDisease4 { get; set; }

    public bool? SkinDisease5 { get; set; }

    public bool? HealthDisease1 { get; set; }

    public bool? HealthDisease2 { get; set; }

    public bool? HealthDisease3 { get; set; }

    public bool? HealthDisease4 { get; set; }

    public bool? HealthDisease5 { get; set; }

    public bool? HealthDisease6 { get; set; }

    public string? HealthStatusOther { get; set; }

    public bool? ImproveDehydrate { get; set; }

    public bool? ImproveWrinkle { get; set; }

    public bool? ImproveAllergy { get; set; }

    public bool? ImprovePore { get; set; }

    public bool? ImproveAcne { get; set; }

    public bool? ImprovePock { get; set; }

    public bool? ImproveNevus { get; set; }

    public bool? ImproveSpot { get; set; }

    public bool? ImproveDarkskin { get; set; }

    public string? ImproveOthers { get; set; }

    public Guid? PkeyNonorderCat { get; set; }

    public bool? IsSms { get; set; }

    public bool? IsFrequenter { get; set; }

    public DateOnly? FrequenterDate { get; set; }

    public bool AccountDisabled { get; set; }

    public bool? SpecialGuest { get; set; }

    public double? SpecialSaleRate { get; set; }

    public bool? PortraitContract { get; set; }

    public string? PortraitContractDescription { get; set; }

    public bool? IsReferral { get; set; }

    public string? ReferCustomerId { get; set; }

    public string? ReferCustomerName { get; set; }

    public bool? FromEditor { get; set; }

    public string? FromEditorName { get; set; }

    public string? PortraitOperationName { get; set; }

    public string? FirstOrderNum { get; set; }

    public bool? DocDisposed { get; set; }

    public bool? DocRetained { get; set; }

    public string? DocRetainedReason { get; set; }

    public string? DocRetainedUser { get; set; }

    public DateTime? DocRetainedDate { get; set; }

    public virtual SysBloodType? BloodTypeNavigation { get; set; }
}
