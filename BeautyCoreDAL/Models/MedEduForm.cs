using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class MedEduForm
{
    public int Id { get; set; }

    public int? MedEduId { get; set; }

    public int? PkeyDoc { get; set; }

    public string? FormNum { get; set; }

    public string? FormName { get; set; }

    public string? FormType { get; set; }

    public byte[]? FormData { get; set; }

    public string? UrlAddress { get; set; }

    public int? SortItem { get; set; }

    public bool? IsRead { get; set; }

    public DateTime? ReadTime { get; set; }

    public bool IsSigned { get; set; }

    public byte[]? ImageData { get; set; }
}
