using ParkingLocator.Model;
using Microsoft.EntityFrameworkCore;
using ParkingLocator.Models;

namespace ParkingLocator
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<ParkingSpace> ParkingSpaces { get; set; }
        public DbSet<ParkingLocation> ParkingLocations { get; set; }
        public DbSet<ParkingBooking> ParkingBookings { get; set; }
        public DbSet<UserFavoriteLocation> UserFavoriteLocations { get; set; }
    }
}
