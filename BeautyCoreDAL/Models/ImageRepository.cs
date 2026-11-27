using System;
using System.Collections.Generic;

namespace BeautyCoreDAL.Models;

public partial class ImageRepository
{
    public string ImgId { get; set; } = null!;

    public byte[]? ImageContent { get; set; }

    public string? ImageName { get; set; }

    public string? ImageDescr { get; set; }

    public string? ImageType { get; set; }

    public int? ImageWidth { get; set; }

    public int? ImageHeight { get; set; }
}
