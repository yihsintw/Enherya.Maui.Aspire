using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Customer3
{
    public string CustId { get; set; } = null!;

    public string? CustCatName { get; set; }

    public string? CustName { get; set; }

    public string? PhoneHome { get; set; }

    public string? PhoneWork { get; set; }

    public string? PhoneMobile { get; set; }

    public string? Email { get; set; }

    public DateOnly? Birthday { get; set; }

    public string? ZipCode { get; set; }

    public string? Address { get; set; }

    public string? NationalId { get; set; }

    public string? Referee { get; set; }

    public string? RefereeCustId { get; set; }

    public string? Sex { get; set; }

    public DateOnly? InitTreatmentDate { get; set; }

    public decimal? Height { get; set; }

    public decimal? Weight { get; set; }

    public string? BloodType { get; set; }

    public bool? MedAllergic { get; set; }

    public string? AllergicMedicines { get; set; }

    public bool? ServeAnxiousMed { get; set; }

    public string? MaritalStatus { get; set; }

    public int? ChildrenBoy { get; set; }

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
}
