using RealEstateSystem.Core.Entities.BaseEntities;
using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Core.Entities;

public class Property : AuditableEntity
{
    //public int Id; 
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PropertyType { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string AreaOrLocation { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public int? Bedrooms { get; set; }
    public int? Bathrooms { get; set; }
    public int AreaSqft { get; set; }
    public int? YearBuilt { get; set; }
    public ICollection<PropertyImage> PropertyImages { get; set; }

}
