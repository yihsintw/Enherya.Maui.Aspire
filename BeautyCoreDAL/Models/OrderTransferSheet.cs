using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class OrderTransferSheet
{
    public Guid Pkey { get; set; }

    public string? OrderNum { get; set; }

    public string? CustId { get; set; }

    public string? CustName { get; set; }

    public int? OrderPrice { get; set; }

    public string? OrderCreateUser { get; set; }

    public DateTime? OrderDate { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }

    public bool? Accepted { get; set; }

    public DateTime? AcceptedDate { get; set; }

    public string? AcceptedUser { get; set; }

    public int? FromTransfererId { get; set; }

    public string? FromTransfererName { get; set; }

    public int? ToTransfereeId { get; set; }

    public string? ToTransfereeName { get; set; }

    public string? ToTransfereeOrderNum { get; set; }

    public DateTime? ToTransfereeOrderDate { get; set; }

    public string? ToTransfereeOrderCreateUser { get; set; }

    public bool? CancelRequest { get; set; }

    public DateTime? CancelRequestDateTime { get; set; }

    public bool? AcceptCancelRequest { get; set; }

    public DateTime? AcceptCancelRequestDateTime { get; set; }

    public string? CancelRequestUser { get; set; }

    public string? AcceptCancelRequestUser { get; set; }
}
