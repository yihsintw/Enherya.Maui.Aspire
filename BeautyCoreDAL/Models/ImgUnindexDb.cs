using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ImgUnindexDb
{
    public Guid Pkey { get; set; }

    public string? DirectoryPath { get; set; }

    public string? FileName { get; set; }

    public string? FileType { get; set; }

    public int? FileSize { get; set; }

    public DateTime? DateCreated { get; set; }

    public DateTime? DateTaken { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }
}
