using RealEstateSystem.Core.Entities.BaseEntities;

namespace RealEstateSystem.Core.Entities;

public class PropertyImage : AuditableEntity
{
    public long PropertyId { get; set; }
    public Property Property { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
    public DateTimeOffset UploadedDate { get; set; }
}
