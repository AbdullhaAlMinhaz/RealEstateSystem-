using RealEstateSystem.Core.Entities.BaseEntities;
namespace RealEstateSystem.Core.Entities;


public class Member : AuditableEntity
{
    public string Name { get; set; }= string.Empty;
    public string PermanentAddress { get; set; } = string.Empty;
    public string PresentAddress { get; set; } = string.Empty;
    public DateTimeOffset DateOfBirth { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string NID { get; set; } = string.Empty;
    public string Picture { get; set; } = string.Empty; 

    public string Password { get; set; } = string.Empty;


    //public bool IsVerified { get; set; }
    //public bool IsActive { get; set; } = true;

    // Seller.cs table
    public string? AgencyName { get; set; }      // was: string
    public string? AgencyLicense { get; set; }   // was: string
    public string? AgencyAddress { get; set; }   // was: string

    // Buyer.CS table


}
