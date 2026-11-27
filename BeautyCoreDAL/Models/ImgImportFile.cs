using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ImgImportFile
{
    public Guid Pkey { get; set; }

    public string? DirectoryPath { get; set; }

    public string? TopDirectoryName { get; set; }

    public string? ParentDirectoryName { get; set; }

    public string? FileFullPath { get; set; }

    public string? FileName { get; set; }

    public string? FileType { get; set; }

    public int? FileSize { get; set; }

    public string? Version { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? IndexDate { get; set; }

    public string? CustId { get; set; }

    public string? CustName { get; set; }
}
