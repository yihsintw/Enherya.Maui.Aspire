using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ElecDoc
{
    /// <summary>
    /// Unique key for uploaded file.
    /// </summary>
    public int Pkey { get; set; }

    public string FileName { get; set; } = null!;

    /// <summary>
    /// Type of file (environmental data upload etc.)
    /// </summary>
    public string? FileType { get; set; }

    /// <summary>
    /// Optional description of the uploaded file.
    /// </summary>
    public string? FileDescription { get; set; }

    public double? FileSize { get; set; }

    /// <summary>
    /// Date the record was last modified.
    /// </summary>
    public DateTime? DateUpdate { get; set; }

    /// <summary>
    /// User login to last modify this record.
    /// </summary>
    public string? UserUpdate { get; set; }

    /// <summary>
    /// The data from the uploaded file.
    /// </summary>
    public byte[]? Data { get; set; }

    public string? FormNum { get; set; }
}
