// DTOs/ParkingSpaceDTOs.cs
using System.ComponentModel.DataAnnotations;

namespace ParkingLocator.DTOs
{
    // Response DTO - updated to include location information
    public class ParkingSpaceResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public string LocationAddress { get; set; }
        public string? SpecificLocation { get; set; }
        public string Type { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal DailyRate { get; set; }
        public List<string> Amenities { get; set; } = new List<string>();
        public List<string> ImageUrls { get; set; } = new List<string>();
        public string Status { get; set; }
        public CurrentBookingDto? CurrentBooking { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // Current booking info (for occupied spaces)
    public class CurrentBookingDto
    {
        public string UserName { get; set; }
        public DateTime EndTime { get; set; }
        public int UserId { get; set; }
    }

    // Create DTO - now requires LocationId
    public class CreateParkingSpaceDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        public int LocationId { get; set; }

        [StringLength(200)]
        public string? SpecificLocation { get; set; }

        [StringLength(20)]
        public string? Type { get; set; } = "standard";

        [Range(0, double.MaxValue, ErrorMessage = "Hourly rate must be a positive number")]
        public decimal? HourlyRate { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessage = "Daily rate must be a positive number")]
        public decimal? DailyRate { get; set; } = 0;

        public List<string>? Amenities { get; set; } = new List<string>();
        public List<string>? ImageUrls { get; set; } = new List<string>();
        public bool? IsAvailable { get; set; } = true;
    }

    public class UpdateParkingSpaceDto
    {
        [StringLength(50)]
        public string? Name { get; set; }

        public int? LocationId { get; set; }

        [StringLength(200)]
        public string? SpecificLocation { get; set; }

        [StringLength(20)]
        public string? Type { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Hourly rate must be a positive number")]
        public decimal? HourlyRate { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Daily rate must be a positive number")]
        public decimal? DailyRate { get; set; }

        public List<string>? Amenities { get; set; }
        public List<string>? ImageUrls { get; set; }

        [StringLength(20)]
        public string? Status { get; set; }
    }
}