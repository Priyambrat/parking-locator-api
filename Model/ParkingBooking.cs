using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingLocator.Models
{
    public class ParkingBooking
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int LocationId { get; set; }

        [Required]
        public int ParkingSpaceId { get; set; }

        [Required]
        public int ParkingOwnerId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(20)]
        public string BookingStatus { get; set; } = "Pending"; // Pending, Confirmed, Cancelled, Completed

        [StringLength(500)]
        public string? SpecialRequests { get; set; }

        [StringLength(20)]
        public string? VehicleType { get; set; }

        [StringLength(20)]
        public string? VehicleNumber { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Computed properties for easier access
        [NotMapped]
        public TimeSpan Duration => EndTime - StartTime;

        [NotMapped]
        public bool IsActive => BookingStatus == "Confirmed" && DateTime.UtcNow >= StartTime && DateTime.UtcNow <= EndTime;

        [NotMapped]
        public bool IsCompleted => BookingStatus == "Completed" || DateTime.UtcNow > EndTime;
    }

    // Enum for better booking status management
    public static class BookingStatus
    {
        public const string Pending = "Pending";
        public const string Confirmed = "Confirmed";
        public const string Cancelled = "Cancelled";
        public const string Completed = "Completed";

        public static readonly string[] AllStatuses = { Pending, Confirmed, Cancelled, Completed };

        public static bool IsValidStatus(string status)
        {
            return AllStatuses.Contains(status, StringComparer.OrdinalIgnoreCase);
        }
    }
}