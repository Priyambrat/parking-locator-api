// Model/ParkingLocation.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingLocator.Model
{
    public class ParkingLocation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(50)]
        public string City { get; set; }

        [StringLength(50)]
        public string State { get; set; }

        [StringLength(10)]
        public string ZipCode { get; set; }

        [StringLength(50)]
        public string Country { get; set; }

        // GPS coordinates
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        // Operating hours
        [StringLength(10)]
        public string? OpeningTime { get; set; } // Format: "08:00"

        [StringLength(10)]
        public string? ClosingTime { get; set; } // Format: "22:00"

        // Days of operation (comma-separated)
        [StringLength(100)]
        public string? OperatingDays { get; set; } // "Monday,Tuesday,Wednesday,Thursday,Friday,Saturday,Sunday"

        [StringLength(20)]
        public string Status { get; set; } = "active"; // active, inactive

        [Required]
        public int ParkingOwnerId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<ParkingSpace> ParkingSpaces { get; set; } = new List<ParkingSpace>();
    }
}