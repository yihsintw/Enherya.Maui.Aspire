using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class VImgToc
{
    public int TocId { get; set; }

    public string? SourceDirectoryPath { get; set; }

    public string? SourceFileName { get; set; }

    public string? DirectoryPath { get; set; }

    public string? FileName { get; set; }

    public string? FileType { get; set; }

    public int? FileSize { get; set; }

    public DateTime? CreateDate { get; set; }

    public bool IsDeleted { get; set; }

    public string? CreateName { get; set; }

    public string? DocName { get; set; }

    public string? DocDescr { get; set; }

    public string? CustId { get; set; }

    public string? CustName { get; set; }

    public DateOnly? CustBirthday { get; set; }

    public string? Doctor { get; set; }

    public string? DoctorId { get; set; }

    public string? Period { get; set; }

    public DateTime? PhotoTime { get; set; }

    public DateTime? IndexDate { get; set; }

    public string? HealDetailNo { get; set; }

    public bool Profile { get; set; }

    public bool Display { get; set; }

    public string? HealName { get; set; }
}
