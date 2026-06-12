using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingLocator.Model
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(15)]
        public string? Phone { get; set; }

        [Required]
        [StringLength(100)]
        public string Password { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [Required]
        public bool AcceptTerms { get; set; }

        [Required]
        public bool AcceptPrivacy { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Business/Parking Owner specific fields

        [StringLength(200)]
        public string? BusinessName { get; set; }

        [StringLength(500)]
        public string? BusinessDescription { get; set; }

        [StringLength(200)]
        public string? BusinessAddress { get; set; }

        [StringLength(100)]
        public string? BusinessType { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? DailyRate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? HourlyRate { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "user"; // user, parkingowner, admin

        public int? TotalSlots { get; set; }

        public string? ProfilePicURL { get; set; }

        public virtual ICollection<ParkingSpace> ParkingSpaces { get; set; } = new List<ParkingSpace>();

        // Computed properties
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        [NotMapped]
        public bool IsParkingOwner => Role?.Equals("ParkingOwner", StringComparison.OrdinalIgnoreCase) == true;

        [NotMapped]
        public bool IsAdmin => Role?.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true;

        [NotMapped]
        public bool IsUser => Role?.Equals("User", StringComparison.OrdinalIgnoreCase) == true;
    }

    // Enum-like constants for User roles
    public static class UserRoles
    {
        public const string User = "User";
        public const string ParkingOwner = "ParkingOwner";
        public const string Admin = "Admin";

        public static readonly string[] AllRoles = { User, ParkingOwner, Admin };

        public static bool IsValidRole(string role)
        {
            return AllRoles.Contains(role, StringComparer.OrdinalIgnoreCase);
        }
    }
}