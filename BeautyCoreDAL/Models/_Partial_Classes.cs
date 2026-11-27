using System.ComponentModel.DataAnnotations.Schema;

namespace BeautyCoreDAL.Models;

public partial class MedEdu
{
    [NotMapped]
    public bool IsCompleted { get; set; }
    [NotMapped]
    public string? IsCompletedImageUrl { get; set; }
}

public partial class MedEduForm
{
    [NotMapped]
    public string? FormTypeImageUrl { get; set; }
    [NotMapped]
    public string? IsReadImageUrl { get; set; }
    [NotMapped]
    public bool ImageDataUpdated { get; set; } = false;
    [NotMapped]
    public bool HasImageData { get; set; } = false;
    [NotMapped]
    public string? HasImageDataUrl { get; set; }
    [NotMapped]
    public string? IsSignedUrl { get; set; }
}

public partial class AppFormFieldNameMapping
{
    [NotMapped]
    public string? FormFieldValue { get; set; }
}