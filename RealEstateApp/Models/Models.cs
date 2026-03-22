using Microsoft.AspNetCore.Identity;

namespace RealEstateApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<Property> Properties { get; set; } = new List<Property>();
        public ICollection<Enquiry> Enquiries { get; set; } = new List<Enquiry>();
    }

    public class Property
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PropertyType { get; set; } = string.Empty; // Apartment, House, Villa, Plot
        public string ListingType { get; set; } = string.Empty;  // Sale, Rent
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public double Area { get; set; } // sq ft
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string AgentId { get; set; } = string.Empty;
        public ApplicationUser? Agent { get; set; }
        public ICollection<PropertyImage> Images { get; set; } = new List<PropertyImage>();
        public ICollection<Enquiry> Enquiries { get; set; } = new List<Enquiry>();
    }

    public class PropertyImage
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public Property? Property { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
    }

    public class Enquiry
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public Property? Property { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        public string Message { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; }
    }
}
