using System.ComponentModel.DataAnnotations;

namespace ParkingLocator.DTOs
{
    public class UserProfileResponseDto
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

    public class UpdateUserProfileDto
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

    public class UserChangePasswordDto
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

    public class UserProfilePictureUploadDto
    {
        [Required]
        public IFormFile ProfilePicture { get; set; }
    }


    public class ParkingLocationsResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Country { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? Description { get; set; }
        public string? OpeningTime { get; set; }
        public string? ClosingTime { get; set; }
        public string? OperatingDays { get; set; }
        public string Status { get; set; }
        public int ParkingOwnerId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateBookingDto
    {
        [Required]
        public int LocationId { get; set; }

        [Required]
        public int ParkingSpaceId { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [StringLength(500)]
        public string SpecialRequests { get; set; }

        [Required]
        [StringLength(20)]
        public string VehicleType { get; set; }

        [StringLength(20)]
        public string VehicleNumber { get; set; }

        [StringLength(20)]
        public string PaymentMethod { get; set; } = "Card";
    }

    public class BookingResponseDto
    {
        public int Id { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public string LocationAddress { get; set; }
        public int ParkingSpaceId { get; set; }
        public string ParkingSpaceName { get; set; }
        public string ParkingSpaceType { get; set; }
        public int ParkingOwnerId { get; set; }
        public int UserId { get; set; }
        public DateTime StartTime { get; set; }
        public string? Duration { get; set; }
        public DateTime EndTime { get; set; }
        public decimal TotalAmount { get; set; }
        public string BookingStatus { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentMethod { get; set; }
        public string TransactionId { get; set; }
        public string SpecialRequests { get; set; }
        public string VehicleType { get; set; }
        public string VehicleNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class UpdateBookingStatusDto
    {
        [Required]
        [StringLength(20)]
        public string BookingStatus { get; set; } // Confirmed, Cancelled, Completed

        [StringLength(500)]
        public string Reason { get; set; }
    }

    public class FavoriteLocationDto
    {
        public int Id { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public string Address { get; set; }
        public int TimesBooked { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime AddedAt { get; set; }
    }

    public class AddFavoriteRequestDto
    {
        [Required]
        public int LocationId { get; set; }
    }
}
