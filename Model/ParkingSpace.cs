// Model/ParkingSpace.cs
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ParkingLocator.Model
{
    public class ParkingSpace
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        // NEW: Reference to ParkingLocation instead of string Location
        [Required]
        public int LocationId { get; set; }

        [StringLength(200)]
        public string? SpecificLocation { get; set; } // e.g., "Floor 2, Section A, Spot 15"

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "available"; // available, unavailable, occupied

        public string Type { get; set; }
        public string HourlyRate { get; set; }
        public string DailyRate { get; set; }
        public string Amenties { get; set; }
        public string ImgUrl { get; set; }

        [Required]
        public int ParkingOwnerId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("LocationId")]
        public virtual ParkingLocation ParkingLocation { get; set; }
    }
}