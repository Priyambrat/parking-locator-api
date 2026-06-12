// DTOs/UnifiedRegistrationDto.cs
using System.ComponentModel.DataAnnotations;

namespace ParkingLocator.DTOs
{
    public class UnifiedRegistrationDto
    {
        // Common fields for all users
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
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "User"; // "admin", "parkingowner", "user"

        // Common optional fields
        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        // Parking Owner specific fields (required only when Role = "parkingowner")
        [StringLength(200)]
        public string? BusinessName { get; set; }

        [StringLength(100)]
        public string? BusinessType { get; set; }

        [StringLength(500)]
        public string? BusinessAddress { get; set; }

        [StringLength(1000)]
        public string? BusinessDescription { get; set; }

        public int? TotalSlots { get; set; }

        [Range(0, 9999.99)]
        public decimal? HourlyRate { get; set; }

        [Range(0, 9999.99)]
        public decimal? DailyRate { get; set; }

        // Agreement fields
        [Required]
        public bool AcceptTerms { get; set; }

        [Required]
        public bool AcceptPrivacy { get; set; }
    }

    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    // Update your existing UserResponseDto class to include these fields:
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? BusinessName { get; set; }
        public string? BusinessType { get; set; }
        public string? BusinessAddress { get; set; }
        public string? BusinessDescription { get; set; }
        public int? TotalSlots { get; set; }
        public decimal? HourlyRate { get; set; }
        public decimal? DailyRate { get; set; }
        public DateTime CreatedAt { get; set; }

        // ADD THESE TWO MISSING PROPERTIES:
        public string Name => $"{FirstName} {LastName}"; // Computed property
        public string Status { get; set; } = string.Empty; // Add this
    }

    public class LoginResponseDto
    {
        public UserResponseDto User { get; set; } = new();
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }

    public class ForgotPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}