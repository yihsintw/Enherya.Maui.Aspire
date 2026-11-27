using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ImgToc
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

    public string? Version { get; set; }

    public Guid? ParentPkey { get; set; }

    public DateTime? PhotoTime { get; set; }

    public virtual ICollection<ImgPropVal> ImgPropVals { get; set; } = new List<ImgPropVal>();
}
