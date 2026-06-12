// DTOs/AdminDTOs.cs
using System.ComponentModel.DataAnnotations;

namespace ParkingLocator.DTOs
{
    public class ParkingOwnerResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Combined first + last name
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string BusinessName { get; set; } = string.Empty;
        public string BusinessType { get; set; } = string.Empty;
        public string BusinessAddress { get; set; } = string.Empty;
        public string BusinessDescription { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty; // Same as BusinessAddress for filtering
        public int TotalSlots { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; } = string.Empty; // active, inactive, pending
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class UpdateParkingOwnerDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string BusinessName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string BusinessType { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string BusinessAddress { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string BusinessDescription { get; set; } = string.Empty;

        [Required]
        [Range(1, 10000)]
        public int TotalSlots { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal HourlyRate { get; set; }

        [Required]
        [Range(0, 9999.99)]
        public decimal DailyRate { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty; // active, inactive, pending
    }

    public class UpdateStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty; // active, inactive, pending
    }

    public class UpdateUserDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = string.Empty; // active, inactive
    }

    public class AdminProfileResponseDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public bool AcceptTerms { get; set; }
        public bool AcceptPrivacy { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class UpdateAdminProfileDto
    {
        [StringLength(50)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? LastName { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(15)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }
    }

    public class AdminChangePasswordDto
    {
        [Required]
        public string CurrentPassword { get; set; }

        [Required]
        [MinLength(8)]
        public string NewPassword { get; set; }

        [Required]
        [Compare("NewPassword")]
        public string ConfirmPassword { get; set; }
    }

    public class AdminProfilePictureUploadDto
    {
        [Required]
        public IFormFile ProfilePicture { get; set; }
    }

}