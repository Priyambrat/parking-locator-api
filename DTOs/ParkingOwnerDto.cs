using System.ComponentModel.DataAnnotations;

namespace ParkingLocator.DTOs
{
    public class ProfileResponseDto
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

        // Parking Owner specific fields
        public string? BusinessName { get; set; }
        public string? BusinessType { get; set; }
        public string? BusinessAddress { get; set; }
        public string? BusinessDescription { get; set; }
        public string? GstNumber { get; set; }
        public string? PanNumber { get; set; }
        public int? TotalSlots { get; set; }
        public decimal? HourlyRate { get; set; }
        public decimal? DailyRate { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class UpdateProfileDto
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

        // Parking Owner specific fields
        [StringLength(200)]
        public string? BusinessName { get; set; }

        [StringLength(100)]
        public string? BusinessType { get; set; }

        [StringLength(500)]
        public string? BusinessAddress { get; set; }

        [StringLength(1000)]
        public string? BusinessDescription { get; set; }

        public int? TotalSlots { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? HourlyRate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? DailyRate { get; set; }
    }

    public class ChangePasswordDto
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

    public class ProfilePictureUploadDto
    {
        [Required]
        public IFormFile ProfilePicture { get; set; }
    }

    public class ParkingOwnerBookingResponseDto
    {
        public int Id { get; set; }
        public UserInfoDto User { get; set; }
        public string Space { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }
        public string Vehicle { get; set; }
        public string PaymentStatus { get; set; }
    }

    public class UserInfoDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    public class DashboardStatsDto
    {
        public int TotalSlots { get; set; }
        public int AvailableSlots { get; set; }
        public int OccupiedSlots { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TodayRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int TotalBookings { get; set; }
        public int ActiveBookings { get; set; }
    }

    public class RecentBookingDto
    {
        public string Id { get; set; }
        public string Customer { get; set; }
        public string Vehicle { get; set; }
        public string Slot { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int Amount { get; set; }
        public string Status { get; set; }
    }
}
