using System.ComponentModel.DataAnnotations;

namespace ParkingLocator.Model
{
    public class UserFavoriteLocation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int LocationId { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual User? User { get; set; }
        public virtual ParkingLocation? ParkingLocation { get; set; }
    }
}
