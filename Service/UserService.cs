using Microsoft.EntityFrameworkCore;
using ParkingLocator.DTOs;
using ParkingLocator.Model;
using ParkingLocator.Models;
using ParkingLocator.Service.IService;

namespace ParkingLocator.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> DeleteUserAsync(int? userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        // For Find Parking Location
        public async Task<List<ParkingLocationsResponseDto>> GetAllLocationsAsync()
        {
            return await _context.ParkingLocations
                .Select(loc => new ParkingLocationsResponseDto
                {
                    Id = loc.Id,
                    Name = loc.Name,
                    Address = loc.Address,
                    City = loc.City,
                    State = loc.State,
                    ZipCode = loc.ZipCode,
                    Country = loc.Country,
                    Latitude = loc.Latitude,
                    Longitude = loc.Longitude,
                    Description = loc.Description,
                    OpeningTime = loc.OpeningTime,
                    ClosingTime = loc.ClosingTime,
                    OperatingDays = loc.OperatingDays,
                    Status = loc.Status,
                    ParkingOwnerId = loc.ParkingOwnerId,
                    CreatedAt = loc.CreatedAt,
                    UpdatedAt = loc.UpdatedAt
                })
                .ToListAsync();
        }

        public async Task<List<ParkingSpaceResponseDto>> GetParkingSpacesByLocationIdAsync(int locationId)
        {
            var spaces = await _context.ParkingSpaces
                .Include(ps => ps.ParkingLocation)
                .Where(ps => ps.LocationId == locationId)
                .ToListAsync();

            return spaces.Select(ps => new ParkingSpaceResponseDto
            {
                Id = ps.Id,
                Name = ps.Name,
                LocationId = ps.LocationId,
                LocationName = ps.ParkingLocation?.Name,
                LocationAddress = ps.ParkingLocation?.Address,
                SpecificLocation = ps.SpecificLocation,
                Type = ps.Type,
                HourlyRate = decimal.TryParse(ps.HourlyRate, out var hRate) ? hRate : 0,
                DailyRate = decimal.TryParse(ps.DailyRate, out var dRate) ? dRate : 0,
                Amenities = ps.Amenties?.Split(',').ToList() ?? new List<string>(),
                ImageUrls = ps.ImgUrl?.Split(',').ToList() ?? new List<string>(),
                Status = ps.Status,
                CreatedAt = ps.CreatedAt,
                UpdatedAt = ps.UpdatedAt
            }).ToList();
        }

        public async Task<BookingResponseDto> CreateBookingAsync(int userId, CreateBookingDto createBookingDto)
        {
            // Validate parking space exists and is available
            var parkingSpace = await _context.ParkingSpaces
                .Include(ps => ps.ParkingLocation)
                .FirstOrDefaultAsync(ps => ps.Id == createBookingDto.ParkingSpaceId);

            if (parkingSpace == null)
                throw new InvalidOperationException("Parking space not found");

            if (parkingSpace.Status.ToLower() != "available")
                throw new InvalidOperationException("Parking space is not available");

            if (parkingSpace.LocationId != createBookingDto.LocationId)
                throw new InvalidOperationException("Parking space does not belong to the specified location");

            // Check availability for the requested time slot
            var isAvailable = await CheckParkingSpaceAvailabilityAsync(
                createBookingDto.ParkingSpaceId,
                createBookingDto.StartTime,
                createBookingDto.EndTime);

            if (!isAvailable)
                throw new InvalidOperationException("Parking space is not available for the requested time slot");

            // Calculate total amount
            var duration = createBookingDto.EndTime - createBookingDto.StartTime;
            var totalHours = (decimal)duration.TotalHours;

            decimal hourlyRate = decimal.TryParse(parkingSpace.HourlyRate, out var hRate) ? hRate : 0;
            decimal dailyRate = decimal.TryParse(parkingSpace.DailyRate, out var dRate) ? dRate : 0;

            decimal totalAmount = 0;
            if (totalHours >= 24 && dailyRate > 0)
            {
                var days = (int)Math.Ceiling(totalHours / 24);
                totalAmount = dailyRate * days;
            }
            else
            {
                totalAmount = hourlyRate * Math.Ceiling(totalHours);
            }

            // Create booking
            var booking = new ParkingBooking
            {
                LocationId = createBookingDto.LocationId,
                ParkingSpaceId = createBookingDto.ParkingSpaceId,
                ParkingOwnerId = parkingSpace.ParkingLocation.ParkingOwnerId,
                UserId = userId,
                StartTime = createBookingDto.StartTime,
                EndTime = createBookingDto.EndTime,
                TotalAmount = totalAmount,
                BookingStatus = "Pending",
                SpecialRequests = createBookingDto.SpecialRequests,
                VehicleType = createBookingDto.VehicleType,
                VehicleNumber = createBookingDto.VehicleNumber,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.ParkingBookings.Add(booking);
            await _context.SaveChangesAsync();

            // Return booking response
            return await GetBookingResponseDto(booking.Id);
        }

        public async Task<List<BookingResponseDto>> GetUserBookingsAsync(int userId)
        {
            var bookings = await _context.ParkingBookings
                .Where(b => b.UserId == userId)
                .ToListAsync();

            var bookingResponses = new List<BookingResponseDto>();

            // Define IST timezone
            var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            foreach (var booking in bookings)
            {
                var location = await _context.ParkingLocations
                    .FirstOrDefaultAsync(l => l.Id == booking.LocationId);

                var parkingSpace = await _context.ParkingSpaces
                    .FirstOrDefaultAsync(ps => ps.Id == booking.ParkingSpaceId);

                var response = new BookingResponseDto
                {
                    Id = booking.Id,
                    LocationId = booking.LocationId,
                    LocationName = location?.Name,
                    LocationAddress = location?.Address,
                    ParkingSpaceId = booking.ParkingSpaceId,
                    ParkingSpaceName = parkingSpace?.Name,
                    ParkingSpaceType = parkingSpace?.Type,
                    ParkingOwnerId = booking.ParkingOwnerId,
                    UserId = booking.UserId,
                    StartTime = TimeZoneInfo.ConvertTimeFromUtc(booking.StartTime, istTimeZone),
                    Duration = (booking.EndTime - booking.StartTime).ToString(@"hh\:mm"),
                    EndTime = TimeZoneInfo.ConvertTimeFromUtc(booking.EndTime, istTimeZone),
                    TotalAmount = booking.TotalAmount,
                    BookingStatus = booking.BookingStatus,
                    SpecialRequests = booking.SpecialRequests,
                    VehicleType = booking.VehicleType,
                    VehicleNumber = booking.VehicleNumber,
                    CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(booking.CreatedAt, istTimeZone),
                    UpdatedAt = TimeZoneInfo.ConvertTimeFromUtc(booking.UpdatedAt, istTimeZone),
                };

                bookingResponses.Add(response);
            }

            return bookingResponses;
        }


        public async Task<BookingResponseDto> GetBookingByIdAsync(int userId, int bookingId)
        {
            var booking = await _context.ParkingBookings
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null)
                throw new InvalidOperationException("Booking not found");

            return await MapToBookingResponseDto(booking);
        }

        public async Task<BookingResponseDto> UpdateBookingStatusAsync(int userId, int bookingId, UpdateBookingStatusDto updateStatusDto)
        {
            var booking = await _context.ParkingBookings
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null)
                throw new InvalidOperationException("Booking not found");

            // Validate status transitions
            if (booking.BookingStatus == "Cancelled" || booking.BookingStatus == "Completed")
                throw new InvalidOperationException("Cannot update status of cancelled or completed booking");

            booking.BookingStatus = updateStatusDto.BookingStatus;
            booking.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetBookingResponseDto(bookingId);
        }

        public async Task<bool> CancelBookingAsync(int userId, int bookingId)
        {
            var booking = await _context.ParkingBookings
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null)
                return false;

            if (booking.BookingStatus == "Cancelled" || booking.BookingStatus == "Completed")
                throw new InvalidOperationException("Cannot cancel booking with current status");

            // Check if booking can be cancelled (e.g., at least 1 hour before start time)
            if (booking.StartTime <= DateTime.UtcNow.AddHours(1))
                throw new InvalidOperationException("Cannot cancel booking less than 1 hour before start time");

            booking.BookingStatus = "Cancelled";
            booking.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CheckParkingSpaceAvailabilityAsync(int parkingSpaceId, DateTime startTime, DateTime endTime)
        {
            var conflictingBookings = await _context.ParkingBookings
                .Where(b => b.ParkingSpaceId == parkingSpaceId &&
                           b.BookingStatus != "Cancelled" &&
                           ((b.StartTime < endTime && b.EndTime > startTime)))
                .AnyAsync();

            return !conflictingBookings;
        }

        private async Task<BookingResponseDto> GetBookingResponseDto(int bookingId)
        {
            var booking = await _context.ParkingBookings
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            return await MapToBookingResponseDto(booking);
        }

        private async Task<BookingResponseDto> MapToBookingResponseDto(ParkingBooking booking)
        {
            // Get related data using separate queries
            var location = await _context.ParkingLocations
                .FirstOrDefaultAsync(l => l.Id == booking.LocationId);

            var parkingSpace = await _context.ParkingSpaces
                .FirstOrDefaultAsync(ps => ps.Id == booking.ParkingSpaceId);

            return new BookingResponseDto
            {
                Id = booking.Id,
                LocationId = booking.LocationId,
                LocationName = location?.Name,
                LocationAddress = location?.Address,
                ParkingSpaceId = booking.ParkingSpaceId,
                ParkingSpaceName = parkingSpace?.Name,
                ParkingSpaceType = parkingSpace?.Type,
                ParkingOwnerId = booking.ParkingOwnerId,
                UserId = booking.UserId,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                TotalAmount = booking.TotalAmount,
                BookingStatus = booking.BookingStatus,
                SpecialRequests = booking.SpecialRequests,
                VehicleType = booking.VehicleType,
                VehicleNumber = booking.VehicleNumber,
                CreatedAt = booking.CreatedAt,
                UpdatedAt = booking.UpdatedAt
            };
        }

        // Add these methods to your UserService
        // UserService implementation - fixed version
        public async Task<bool> AddToFavoritesAsync(int userId, int locationId)
        {
            // Check if location exists
            var locationExists = await _context.ParkingLocations
                .AnyAsync(l => l.Id == locationId);

            if (!locationExists)
                throw new InvalidOperationException("Location not found");

            // Check if already in favorites
            var existingFavorite = await _context.UserFavoriteLocations
                .FirstOrDefaultAsync(f => f.UserId == userId && f.LocationId == locationId);

            if (existingFavorite != null)
                throw new InvalidOperationException("Location is already in favorites");

            var favorite = new UserFavoriteLocation
            {
                UserId = userId,
                LocationId = locationId,
                CreatedAt = DateTime.Now
            };

            _context.UserFavoriteLocations.Add(favorite);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveFromFavoritesAsync(int userId, int locationId)
        {
            var favorite = await _context.UserFavoriteLocations
                .FirstOrDefaultAsync(f => f.UserId == userId && f.LocationId == locationId);

            if (favorite == null)
                throw new InvalidOperationException("Location not found in favorites");

            _context.UserFavoriteLocations.Remove(favorite);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<FavoriteLocationDto>> GetUserFavoriteLocationsAsync(int userId)
        {
            var favorites = await _context.UserFavoriteLocations
                .Where(f => f.UserId == userId)
                .ToListAsync();

            var favoriteLocationDtos = new List<FavoriteLocationDto>();

            foreach (var favorite in favorites)
            {
                // Get parking location data based on LocationId
                var parkingLocation = await _context.ParkingLocations
                    .FirstOrDefaultAsync(l => l.Id == favorite.LocationId);

                if (parkingLocation == null)
                {
                    Console.WriteLine($"Warning: ParkingLocation with ID {favorite.LocationId} not found");
                    continue; // Skip this favorite if location doesn't exist
                }

                // Get booking statistics for this user and location
                var bookingStats = await _context.ParkingBookings
                    .Where(b => b.UserId == userId && b.LocationId == favorite.LocationId && b.BookingStatus.ToLower() != "Cancelled")
                    .GroupBy(b => b.LocationId)
                    .Select(g => new {
                        TimesBooked = g.Count(),
                        TotalSpent = g.Sum(b => b.TotalAmount)
                    })
                    .FirstOrDefaultAsync();

                var favoriteDto = new FavoriteLocationDto
                {
                    Id = favorite.Id,
                    LocationId = favorite.LocationId,
                    LocationName = parkingLocation.Name ?? "",
                    Address = parkingLocation.Address ?? "",
                    TimesBooked = bookingStats?.TimesBooked ?? 0,
                    TotalSpent = bookingStats?.TotalSpent ?? 0,
                    Latitude = parkingLocation.Latitude ?? 0m,
                    Longitude = parkingLocation.Longitude ?? 0m,
                    AddedAt = favorite.CreatedAt,
                };

                favoriteLocationDtos.Add(favoriteDto);
            }

            return favoriteLocationDtos.OrderByDescending(f => f.TimesBooked).ToList();
        }

        public async Task<bool> IsLocationInFavoritesAsync(int userId, int locationId)
        {
            return await _context.UserFavoriteLocations
                .AnyAsync(f => f.UserId == userId && f.LocationId == locationId);
        }
    }
}