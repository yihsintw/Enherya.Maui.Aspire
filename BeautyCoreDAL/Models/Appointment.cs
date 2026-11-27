using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class Appointment
{
    public Guid Pkey { get; set; }

    public string? EmpId { get; set; }

    public string? Subject { get; set; }

    public DateTime? StartDateTime { get; set; }

    public DateTime? EndDateTime { get; set; }

    public string? Location { get; set; }

    public string? Description { get; set; }

    public bool? AllDayEvent { get; set; }

    public bool? ReminderEnabled { get; set; }

    public int? ReminderInterval { get; set; }

    public int? ReminderUnits { get; set; }

    public Guid? RecurrenceId { get; set; }

    public byte[]? Recurrence { get; set; }

    public DateTime? OriginalStartDateTime { get; set; }

    public string? DataKey { get; set; }

    public byte[]? AllProperties { get; set; }

    public string? CustId { get; set; }

    public string? RegId { get; set; }

    public bool? SignIn { get; set; }

    public bool? CheckOut { get; set; }

    public string? CreateId { get; set; }

    public DateTime CreateDate { get; set; }

    public string? UpdateId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public DateTime? SignInDateTime { get; set; }

    public DateTime? CheckOutDateTime { get; set; }

    public string? OrderNum { get; set; }

    public Guid? OrditemPkey { get; set; }

    public string? CustName { get; set; }

    public bool? IsNewCust { get; set; }

    public string? Remarks { get; set; }

    public string? EventName { get; set; }

    public string? EventDescr { get; set; }

    public int? OpRoom { get; set; }

    public int? FacilityId { get; set; }

    public string? PractitionerId { get; set; }

    public string? PractitionerName { get; set; }

    public string? NewCustType { get; set; }

    public string? OnlineEditorName { get; set; }
}
