using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class RecordItem
{
    public int RecordItemId { get; set; }

    public int? RecordId { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? UpdateUser { get; set; }

    public DateTime? UpdateDate { get; set; }

    public DateOnly? ExecuteDate { get; set; }

    public string? ExecuteTime { get; set; }

    public int? TotalHours { get; set; }

    public int? TotalMinutes { get; set; }

    public string? TimePeriod { get; set; }

    public double? Qty { get; set; }

    public string? Comment { get; set; }

    public double? DoctorPerc { get; set; }

    public string? DoctorUnit { get; set; }

    public bool? DoctorBonusPerc { get; set; }

    public bool? DoctorBonusUnit { get; set; }

    public bool? DoctorBonusPart { get; set; }

    public bool? DoctorBonusSingle { get; set; }

    public int? DoctorCountPart { get; set; }

    public int? DoctorCountSingle { get; set; }

    public double? DoctorUnitVolume { get; set; }

    public int? AnesthesiaCost { get; set; }

    public string? ExecuteTimeEnd { get; set; }

    public string? TimePeriodEnd { get; set; }

    public string? DoctorExecuteTimeFrom { get; set; }

    public string? DoctorTimePeriodFrom { get; set; }

    public string? DoctorExecuteTimeEnd { get; set; }

    public string? DoctorTimePeriodEnd { get; set; }

    public bool IsReviewed { get; set; }

    public int? DoctorTotalHours { get; set; }

    public int? DoctorTotalMinutes { get; set; }

    public string? DoctorActualUnit { get; set; }

    public double? DoctorActualQty { get; set; }

    public string? ReviewUser { get; set; }

    public DateTime? ReviewDate { get; set; }

    public int? ExamFee { get; set; }

    public string? AnesthExecuteTimeFrom { get; set; }

    public string? AnesthTimePeriodFrom { get; set; }

    public string? AnesthExecuteTimeEnd { get; set; }

    public string? AnesthTimePeriodEnd { get; set; }

    public int? AnesthTotalHours { get; set; }

    public int? AnesthTotalMinutes { get; set; }

    public virtual Record? Record { get; set; }

    public virtual ICollection<RecordItemAnesthetist> RecordItemAnesthetists { get; set; } = new List<RecordItemAnesthetist>();

    public virtual ICollection<RecordItemDoctor> RecordItemDoctors { get; set; } = new List<RecordItemDoctor>();

    public virtual ICollection<RecordItemNurse> RecordItemNurses { get; set; } = new List<RecordItemNurse>();

    public virtual ICollection<RecordItemPractitionerService> RecordItemPractitionerServices { get; set; } = new List<RecordItemPractitionerService>();

    public virtual ICollection<RecordItemPractitioner> RecordItemPractitioners { get; set; } = new List<RecordItemPractitioner>();

    public virtual ICollection<RecordItemProd> RecordItemProds { get; set; } = new List<RecordItemProd>();
}
