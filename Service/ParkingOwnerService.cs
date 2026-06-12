// Service/ParkingOwnerService.cs
using Microsoft.EntityFrameworkCore;
using ParkingLocator.DTOs;
using ParkingLocator.Model;
using ParkingLocator.Models;
using ParkingLocator.Service.IService;
using SendGrid.Helpers.Errors.Model;

namespace ParkingLocator.Service
{
    public class ParkingOwnerService : IParkingOwnerService
    {
        private readonly AppDbContext _context;

        public ParkingOwnerService(AppDbContext context)
        {
            _context = context;
        }

        // =================== PARKING LOCATION METHODS ===================

        public async Task<IEnumerable<ParkingLocationResponseDto>> GetLocationsByOwnerIdAsync(int ownerId)
        {
            var locations = await _context.ParkingLocations
                .Where(pl => pl.ParkingOwnerId == ownerId)
                .Include(pl => pl.ParkingSpaces)
                .OrderBy(pl => pl.Name)
                .ToListAsync();

            return locations.Select(location => new ParkingLocationResponseDto
            {
                Id = location.Id,
                Name = location.Name,
                Address = location.Address,
                City = location.City,
                State = location.State,
                ZipCode = location.ZipCode,
                Country = location.Country,
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Description = location.Description,
                OpeningTime = location.OpeningTime,
                ClosingTime = location.ClosingTime,
                OperatingDays = !string.IsNullOrEmpty(location.OperatingDays)
                    ? location.OperatingDays.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                Status = location.Status,
                TotalSpaces = location.ParkingSpaces.Count,
                AvailableSpaces = location.ParkingSpaces.Count(s => s.Status == "available"),
                OccupiedSpaces = location.ParkingSpaces.Count(s => s.Status == "occupied"),
                CreatedAt = location.CreatedAt,
                UpdatedAt = location.UpdatedAt
            });
        }

        public async Task<ParkingLocationResponseDto> GetLocationByIdAsync(int locationId, int ownerId)
        {
            var location = await _context.ParkingLocations
                .Include(pl => pl.ParkingSpaces)
                .FirstOrDefaultAsync(pl => pl.Id == locationId && pl.ParkingOwnerId == ownerId);

            if (location == null)
            {
                throw new NotFoundException($"Parking location with ID {locationId} not found");
            }

            return new ParkingLocationResponseDto
            {
                Id = location.Id,
                Name = location.Name,
                Address = location.Address,
                City = location.City,
                State = location.State,
                ZipCode = location.ZipCode,
                Country = location.Country,
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Description = location.Description,
                OpeningTime = location.OpeningTime,
                ClosingTime = location.ClosingTime,
                OperatingDays = !string.IsNullOrEmpty(location.OperatingDays)
                    ? location.OperatingDays.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                Status = location.Status,
                TotalSpaces = location.ParkingSpaces.Count,
                AvailableSpaces = location.ParkingSpaces.Count(s => s.Status == "available"),
                OccupiedSpaces = location.ParkingSpaces.Count(s => s.Status == "occupied"),
                CreatedAt = location.CreatedAt,
                UpdatedAt = location.UpdatedAt
            };
        }

        public async Task<ParkingLocationResponseDto> CreateLocationAsync(CreateParkingLocationDto createDto, int ownerId)
        {
            // Check if location name already exists for this owner
            var existingLocation = await _context.ParkingLocations
                .FirstOrDefaultAsync(pl => pl.Name == createDto.Name && pl.ParkingOwnerId == ownerId);
            if (existingLocation != null)
            {
                throw new InvalidOperationException($"Parking location with name '{createDto.Name}' already exists");
            }

            var location = new ParkingLocation
            {
                Name = createDto.Name,
                Address = createDto.Address,
                City = createDto.City,
                State = createDto.State,
                ZipCode = createDto.ZipCode,
                Country = createDto.Country,
                Latitude = createDto.Latitude,
                Longitude = createDto.Longitude,
                Description = createDto.Description,
                OpeningTime = createDto.OpeningTime,
                ClosingTime = createDto.ClosingTime,
                OperatingDays = createDto.OperatingDays != null && createDto.OperatingDays.Any()
                    ? string.Join(",", createDto.OperatingDays)
                    : string.Empty,
                ParkingOwnerId = ownerId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.ParkingLocations.Add(location);
            await _context.SaveChangesAsync();

            return new ParkingLocationResponseDto
            {
                Id = location.Id,
                Name = location.Name,
                Address = location.Address,
                City = location.City,
                State = location.State,
                ZipCode = location.ZipCode,
                Country = location.Country,
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Description = location.Description,
                OpeningTime = location.OpeningTime,
                ClosingTime = location.ClosingTime,
                OperatingDays = !string.IsNullOrEmpty(location.OperatingDays)
                    ? location.OperatingDays.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                Status = location.Status,
                TotalSpaces = 0,
                AvailableSpaces = 0,
                OccupiedSpaces = 0,
                CreatedAt = location.CreatedAt,
                UpdatedAt = location.UpdatedAt
            };
        }

        public async Task<ParkingLocationResponseDto> UpdateLocationAsync(int locationId, UpdateParkingLocationDto updateDto, int ownerId)
        {
            var location = await _context.ParkingLocations
                .Include(pl => pl.ParkingSpaces)
                .FirstOrDefaultAsync(pl => pl.Id == locationId && pl.ParkingOwnerId == ownerId);

            if (location == null)
            {
                throw new NotFoundException($"Parking location with ID {locationId} not found");
            }

            // Check if trying to update name and if it conflicts with existing location
            if (!string.IsNullOrEmpty(updateDto.Name) && updateDto.Name != location.Name)
            {
                var existingLocation = await _context.ParkingLocations
                    .FirstOrDefaultAsync(pl => pl.Name == updateDto.Name && pl.ParkingOwnerId == ownerId && pl.Id != locationId);
                if (existingLocation != null)
                {
                    throw new InvalidOperationException($"Parking location with name '{updateDto.Name}' already exists");
                }
                location.Name = updateDto.Name;
            }

            // Update other properties if provided
            if (!string.IsNullOrEmpty(updateDto.Address))
                location.Address = updateDto.Address;

            if (!string.IsNullOrEmpty(updateDto.City))
                location.City = updateDto.City;

            if (!string.IsNullOrEmpty(updateDto.State))
                location.State = updateDto.State;

            if (!string.IsNullOrEmpty(updateDto.ZipCode))
                location.ZipCode = updateDto.ZipCode;

            if (!string.IsNullOrEmpty(updateDto.Country))
                location.Country = updateDto.Country;

            if (updateDto.Latitude.HasValue)
                location.Latitude = updateDto.Latitude;

            if (updateDto.Longitude.HasValue)
                location.Longitude = updateDto.Longitude;

            if (updateDto.Description != null)
                location.Description = updateDto.Description;

            if (!string.IsNullOrEmpty(updateDto.OpeningTime))
                location.OpeningTime = updateDto.OpeningTime;

            if (!string.IsNullOrEmpty(updateDto.ClosingTime))
                location.ClosingTime = updateDto.ClosingTime;

            if (updateDto.OperatingDays != null)
                location.OperatingDays = updateDto.OperatingDays.Any()
                    ? string.Join(",", updateDto.OperatingDays)
                    : string.Empty;

            if (!string.IsNullOrEmpty(updateDto.Status))
            {
                var validStatuses = new[] { "active", "inactive" };
                if (!validStatuses.Contains(updateDto.Status.ToLower()))
                {
                    throw new ArgumentException("Invalid status. Must be 'active' or 'inactive'");
                }
                location.Status = updateDto.Status.ToLower();
            }

            location.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new ParkingLocationResponseDto
            {
                Id = location.Id,
                Name = location.Name,
                Address = location.Address,
                City = location.City,
                State = location.State,
                ZipCode = location.ZipCode,
                Country = location.Country,
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Description = location.Description,
                OpeningTime = location.OpeningTime,
                ClosingTime = location.ClosingTime,
                OperatingDays = !string.IsNullOrEmpty(location.OperatingDays)
                    ? location.OperatingDays.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                Status = location.Status,
                TotalSpaces = location.ParkingSpaces.Count,
                AvailableSpaces = location.ParkingSpaces.Count(s => s.Status == "available"),
                OccupiedSpaces = location.ParkingSpaces.Count(s => s.Status == "occupied"),
                CreatedAt = location.CreatedAt,
                UpdatedAt = location.UpdatedAt
            };
        }

        public async Task<bool> DeleteLocationAsync(int locationId, int ownerId)
        {
            var location = await _context.ParkingLocations
                .Include(pl => pl.ParkingSpaces)
                .FirstOrDefaultAsync(pl => pl.Id == locationId && pl.ParkingOwnerId == ownerId);

            if (location == null)
                return false;

            // Cannot delete location if it has parking spaces
            if (location.ParkingSpaces.Any())
            {
                throw new InvalidOperationException("Cannot delete location that contains parking spaces. Please delete all parking spaces first.");
            }

            _context.ParkingLocations.Remove(location);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<ParkingLocationResponseDto?> ToggleLocationStatusAsync(int locationId, int ownerId)
        {
            var location = await _context.ParkingLocations
                .Include(pl => pl.ParkingSpaces)
                .FirstOrDefaultAsync(pl => pl.Id == locationId && pl.ParkingOwnerId == ownerId);

            if (location == null)
                return null;

            // Toggle between active and inactive
            location.Status = location.Status == "active" ? "inactive" : "active";
            location.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new ParkingLocationResponseDto
            {
                Id = location.Id,
                Name = location.Name,
                Address = location.Address,
                City = location.City,
                State = location.State,
                ZipCode = location.ZipCode,
                Country = location.Country,
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Description = location.Description,
                OpeningTime = location.OpeningTime,
                ClosingTime = location.ClosingTime,
                OperatingDays = !string.IsNullOrEmpty(location.OperatingDays)
                    ? location.OperatingDays.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                Status = location.Status,
                TotalSpaces = location.ParkingSpaces.Count,
                AvailableSpaces = location.ParkingSpaces.Count(s => s.Status == "available"),
                OccupiedSpaces = location.ParkingSpaces.Count(s => s.Status == "occupied"),
                CreatedAt = location.CreatedAt,
                UpdatedAt = location.UpdatedAt
            };
        }

        public async Task<bool> LocationExistsAsync(int locationId, int ownerId)
        {
            return await _context.ParkingLocations
                .AnyAsync(pl => pl.Id == locationId && pl.ParkingOwnerId == ownerId);
        }

        // =================== PARKING SPACES METHODS ===================

        public async Task<IEnumerable<ParkingSpaceResponseDto>> GetParkingSpacesByOwnerIdAsync(int ownerId)
        {
            var spaces = await _context.ParkingSpaces
                .Where(ps => ps.ParkingOwnerId == ownerId)
                .Include(ps => ps.ParkingLocation)
                .OrderBy(ps => ps.Name)
                .ToListAsync();

            return spaces.Select(space => new ParkingSpaceResponseDto
            {
                Id = space.Id,
                Name = space.Name,
                LocationId = space.LocationId,
                LocationName = space.ParkingLocation.Name,
                LocationAddress = space.ParkingLocation.Address,
                SpecificLocation = space.SpecificLocation,
                Type = space.Type ?? "standard",
                HourlyRate = decimal.TryParse(space.HourlyRate, out var hourlyRate) ? hourlyRate : 0,
                DailyRate = decimal.TryParse(space.DailyRate, out var dailyRate) ? dailyRate : 0,
                Amenities = !string.IsNullOrEmpty(space.Amenties)
                    ? space.Amenties.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                ImageUrls = !string.IsNullOrEmpty(space.ImgUrl)
                    ? space.ImgUrl.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                Status = space.Status,
                CurrentBooking = GetCurrentBookingForSpace(space.Id),
                CreatedAt = space.CreatedAt,
                UpdatedAt = space.UpdatedAt
            });
        }

        public async Task<IEnumerable<ParkingSpaceResponseDto>> GetParkingSpacesByLocationIdAsync(int locationId, int ownerId)
        {
            // First verify the location belongs to the owner
            var locationExists = await _context.ParkingLocations
                .AnyAsync(pl => pl.Id == locationId && pl.ParkingOwnerId == ownerId);

            if (!locationExists)
            {
                throw new NotFoundException($"Parking location with ID {locationId} not found");
            }

            var spaces = await _context.ParkingSpaces
                .Where(ps => ps.LocationId == locationId && ps.ParkingOwnerId == ownerId)
                .Include(ps => ps.ParkingLocation)
                .OrderBy(ps => ps.Name)
                .ToListAsync();

            return spaces.Select(space => new ParkingSpaceResponseDto
            {
                Id = space.Id,
                Name = space.Name,
                LocationId = space.LocationId,
                LocationName = space.ParkingLocation.Name,
                LocationAddress = space.ParkingLocation.Address,
                SpecificLocation = space.SpecificLocation,
                Type = space.Type ?? "standard",
                HourlyRate = decimal.TryParse(space.HourlyRate, out var hourlyRate) ? hourlyRate : 0,
                DailyRate = decimal.TryParse(space.DailyRate, out var dailyRate) ? dailyRate : 0,
                Amenities = !string.IsNullOrEmpty(space.Amenties)
                    ? space.Amenties.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                ImageUrls = !string.IsNullOrEmpty(space.ImgUrl)
                    ? space.ImgUrl.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                Status = space.Status,
                CurrentBooking = GetCurrentBookingForSpace(space.Id),
                CreatedAt = space.CreatedAt,
                UpdatedAt = space.UpdatedAt
            });
        }

        public async Task<ParkingSpaceResponseDto> GetParkingSpaceByIdAsync(int spaceId, int ownerId)
        {
            var parkingSpace = await _context.ParkingSpaces
                .Include(ps => ps.ParkingLocation)
                .FirstOrDefaultAsync(ps => ps.Id == spaceId && ps.ParkingOwnerId == ownerId);

            if (parkingSpace == null)
            {
                throw new NotFoundException($"Parking space with ID {spaceId} not found");
            }

            return new ParkingSpaceResponseDto
            {
                Id = parkingSpace.Id,
                Name = parkingSpace.Name,
                LocationId = parkingSpace.LocationId,
                LocationName = parkingSpace.ParkingLocation.Name,
                LocationAddress = parkingSpace.ParkingLocation.Address,
                SpecificLocation = parkingSpace.SpecificLocation,
                Type = parkingSpace.Type ?? "standard",
                HourlyRate = decimal.TryParse(parkingSpace.HourlyRate, out var hourlyRate) ? hourlyRate : 0,
                DailyRate = decimal.TryParse(parkingSpace.DailyRate, out var dailyRate) ? dailyRate : 0,
                Amenities = !string.IsNullOrEmpty(parkingSpace.Amenties)
                    ? parkingSpace.Amenties.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                ImageUrls = !string.IsNullOrEmpty(parkingSpace.ImgUrl)
                    ? parkingSpace.ImgUrl.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                Status = parkingSpace.Status,
                CurrentBooking = null, // Load actual booking data if needed
                CreatedAt = parkingSpace.CreatedAt,
                UpdatedAt = parkingSpace.UpdatedAt
            };
        }

        public async Task<ParkingSpaceResponseDto> CreateParkingSpaceAsync(CreateParkingSpaceDto createDto, int ownerId)
        {
            // Validate that the location exists and belongs to the owner
            var location = await _context.ParkingLocations
                .FirstOrDefaultAsync(pl => pl.Id == createDto.LocationId && pl.ParkingOwnerId == ownerId);

            if (location == null)
            {
                throw new NotFoundException($"Parking location with ID {createDto.LocationId} not found or does not belong to you");
            }

            // Check if parking space name already exists for this owner
            var existingSpace = await _context.ParkingSpaces
                .FirstOrDefaultAsync(ps => ps.Name == createDto.Name && ps.ParkingOwnerId == ownerId);
            if (existingSpace != null)
            {
                throw new InvalidOperationException($"Parking space with name '{createDto.Name}' already exists");
            }

            var parkingSpace = new ParkingSpace
            {
                Name = createDto.Name,
                LocationId = createDto.LocationId,
                SpecificLocation = createDto.SpecificLocation,
                Type = createDto.Type ?? "standard",
                HourlyRate = createDto.HourlyRate?.ToString() ?? "0",
                DailyRate = createDto.DailyRate?.ToString() ?? "0",
                Amenties = createDto.Amenities != null && createDto.Amenities.Any()
                    ? string.Join(",", createDto.Amenities)
                    : string.Empty,
                ImgUrl = createDto.ImageUrls != null && createDto.ImageUrls.Any()
                    ? string.Join(",", createDto.ImageUrls)
                    : string.Empty,
                Status = createDto.IsAvailable.HasValue && !createDto.IsAvailable.Value
                    ? "unavailable"
                    : "available",
                ParkingOwnerId = ownerId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.ParkingSpaces.Add(parkingSpace);
            await _context.SaveChangesAsync();

            // Load the parking space with location for response
            var createdSpace = await _context.ParkingSpaces
                .Include(ps => ps.ParkingLocation)
                .FirstOrDefaultAsync(ps => ps.Id == parkingSpace.Id);

            return new ParkingSpaceResponseDto
            {
                Id = createdSpace.Id,
                Name = createdSpace.Name,
                LocationId = createdSpace.LocationId,
                LocationName = createdSpace.ParkingLocation.Name,
                LocationAddress = createdSpace.ParkingLocation.Address,
                SpecificLocation = createdSpace.SpecificLocation,
                Type = createdSpace.Type,
                HourlyRate = decimal.TryParse(createdSpace.HourlyRate, out var hourlyRate) ? hourlyRate : 0,
                DailyRate = decimal.TryParse(createdSpace.DailyRate, out var dailyRate) ? dailyRate : 0,
                Amenities = !string.IsNullOrEmpty(createdSpace.Amenties)
                    ? createdSpace.Amenties.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                ImageUrls = !string.IsNullOrEmpty(createdSpace.ImgUrl)
                    ? createdSpace.ImgUrl.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                Status = createdSpace.Status,
                CurrentBooking = null,
                CreatedAt = createdSpace.CreatedAt,
                UpdatedAt = createdSpace.UpdatedAt
            };
        }

        public async Task<ParkingSpaceResponseDto> UpdateParkingSpaceAsync(int spaceId, UpdateParkingSpaceDto updateDto, int ownerId)
        {
            var parkingSpace = await _context.ParkingSpaces
                .Include(ps => ps.ParkingLocation)
                .FirstOrDefaultAsync(ps => ps.Id == spaceId && ps.ParkingOwnerId == ownerId);

            if (parkingSpace == null)
            {
                throw new NotFoundException($"Parking space with ID {spaceId} not found");
            }

            // Check if trying to update name and if it conflicts with existing space
            if (!string.IsNullOrEmpty(updateDto.Name) && updateDto.Name != parkingSpace.Name)
            {
                var existingSpace = await _context.ParkingSpaces
                    .FirstOrDefaultAsync(ps => ps.Name == updateDto.Name && ps.ParkingOwnerId == ownerId && ps.Id != spaceId);
                if (existingSpace != null)
                {
                    throw new InvalidOperationException($"Parking space with name '{updateDto.Name}' already exists");
                }
                parkingSpace.Name = updateDto.Name;
            }

            // If location is being updated, validate it exists and belongs to owner
            if (updateDto.LocationId.HasValue && updateDto.LocationId != parkingSpace.LocationId)
            {
                var location = await _context.ParkingLocations
                    .FirstOrDefaultAsync(pl => pl.Id == updateDto.LocationId.Value && pl.ParkingOwnerId == ownerId);
                if (location == null)
                {
                    throw new NotFoundException($"Parking location with ID {updateDto.LocationId} not found or does not belong to you");
                }
                parkingSpace.LocationId = updateDto.LocationId.Value;
            }

            // Update other properties if provided
            if (!string.IsNullOrEmpty(updateDto.SpecificLocation))
                parkingSpace.SpecificLocation = updateDto.SpecificLocation;

            if (!string.IsNullOrEmpty(updateDto.Type))
                parkingSpace.Type = updateDto.Type;

            if (updateDto.HourlyRate.HasValue)
                parkingSpace.HourlyRate = updateDto.HourlyRate.Value.ToString();

            if (updateDto.DailyRate.HasValue)
                parkingSpace.DailyRate = updateDto.DailyRate.Value.ToString();

            if (updateDto.Amenities != null)
                parkingSpace.Amenties = updateDto.Amenities.Any()
                    ? string.Join(",", updateDto.Amenities)
                    : string.Empty;

            if (updateDto.ImageUrls != null)
                parkingSpace.ImgUrl = updateDto.ImageUrls.Any()
                    ? string.Join(",", updateDto.ImageUrls)
                    : string.Empty;

            if (!string.IsNullOrEmpty(updateDto.Status))
            {
                // Validate status values
                var validStatuses = new[] { "available", "unavailable", "occupied" };
                if (!validStatuses.Contains(updateDto.Status.ToLower()))
                {
                    throw new ArgumentException("Invalid status. Must be 'available', 'unavailable', or 'occupied'");
                }
                parkingSpace.Status = updateDto.Status.ToLower();
            }

            parkingSpace.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Reload with updated location if changed
            if (updateDto.LocationId.HasValue)
            {
                parkingSpace = await _context.ParkingSpaces
                    .Include(ps => ps.ParkingLocation)
                    .FirstOrDefaultAsync(ps => ps.Id == spaceId);
            }

            return new ParkingSpaceResponseDto
            {
                Id = parkingSpace.Id,
                Name = parkingSpace.Name,
                LocationId = parkingSpace.LocationId,
                LocationName = parkingSpace.ParkingLocation.Name,
                LocationAddress = parkingSpace.ParkingLocation.Address,
                SpecificLocation = parkingSpace.SpecificLocation,
                Type = parkingSpace.Type,
                HourlyRate = decimal.TryParse(parkingSpace.HourlyRate, out var hourlyRate) ? hourlyRate : 0,
                DailyRate = decimal.TryParse(parkingSpace.DailyRate, out var dailyRate) ? dailyRate : 0,
                Amenities = !string.IsNullOrEmpty(parkingSpace.Amenties)
                    ? parkingSpace.Amenties.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                ImageUrls = !string.IsNullOrEmpty(parkingSpace.ImgUrl)
                    ? parkingSpace.ImgUrl.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                Status = parkingSpace.Status,
                CurrentBooking = null, // You might want to load actual booking data here
                CreatedAt = parkingSpace.CreatedAt,
                UpdatedAt = parkingSpace.UpdatedAt
            };
        }

        public async Task<bool> DeleteParkingSpaceAsync(int spaceId, int ownerId)
        {
            var space = await _context.ParkingSpaces
                .FirstOrDefaultAsync(ps => ps.Id == spaceId && ps.ParkingOwnerId == ownerId);

            if (space == null)
                return false;

            // Cannot delete occupied spaces
            if (space.Status == "occupied")
            {
                throw new InvalidOperationException("Cannot delete an occupied parking space");
            }

            _context.ParkingSpaces.Remove(space);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<ParkingSpaceResponseDto?> ToggleParkingSpaceStatusAsync(int spaceId, int ownerId)
        {
            var space = await _context.ParkingSpaces
                .Include(ps => ps.ParkingLocation)
                .FirstOrDefaultAsync(ps => ps.Id == spaceId && ps.ParkingOwnerId == ownerId);

            if (space == null)
                return null;

            // Cannot toggle occupied spaces
            if (space.Status == "occupied")
            {
                throw new InvalidOperationException("Cannot toggle status of an occupied parking space");
            }

            // Toggle between available and unavailable
            space.Status = space.Status == "available" ? "unavailable" : "available";
            space.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new ParkingSpaceResponseDto
            {
                Id = space.Id,
                Name = space.Name,
                LocationId = space.LocationId,
                LocationName = space.ParkingLocation.Name,
                LocationAddress = space.ParkingLocation.Address,
                SpecificLocation = space.SpecificLocation,
                Status = space.Status,
                CurrentBooking = GetCurrentBookingForSpace(space.Id),
                CreatedAt = space.CreatedAt,
                UpdatedAt = space.UpdatedAt
            };
        }

        // Helper method to get current booking info (implement based on your booking system)
        private CurrentBookingDto? GetCurrentBookingForSpace(int spaceId)
        {
            var now = DateTime.UtcNow;

            var currentBooking = (from booking in _context.ParkingBookings
                                  join user in _context.Users on booking.UserId equals user.Id
                                  where booking.ParkingSpaceId == spaceId &&
                                        booking.BookingStatus != "Cancelled" &&
                                        now >= booking.StartTime &&
                                        now <= booking.EndTime
                                  select new CurrentBookingDto
                                  {
                                      UserName = user.FirstName + " " + user.LastName,
                                      EndTime = booking.EndTime,
                                      UserId = booking.UserId
                                  }).FirstOrDefault();

            return currentBooking;
        }

        public async Task<List<ParkingOwnerBookingResponseDto>> GetBookingsByOwnerIdAsync(int ownerId)
        {
            var bookings = await (from booking in _context.ParkingBookings
                                  join user in _context.Users on booking.UserId equals user.Id
                                  join parkingSpace in _context.ParkingSpaces on booking.ParkingSpaceId equals parkingSpace.Id
                                  where booking.ParkingOwnerId == ownerId
                                  orderby booking.CreatedAt descending
                                  select new
                                  {
                                      Id = booking.Id,
                                      UserFirstName = user.FirstName,
                                      UserLastName = user.LastName,
                                      UserEmail = user.Email,
                                      UserPhone = user.Phone,
                                      SpaceName = parkingSpace.Name,
                                      StartTime = booking.StartTime,
                                      EndTime = booking.EndTime,
                                      TotalAmount = booking.TotalAmount,
                                      BookingStatus = booking.BookingStatus,
                                      VehicleNumber = booking.VehicleNumber
                                  }).ToListAsync();

            var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Map to DTO after data is retrieved from database
            var result = bookings.Select(b => new ParkingOwnerBookingResponseDto
            {
                Id = b.Id,
                User = new UserInfoDto
                {
                    Name = b.UserFirstName + " " + b.UserLastName,
                    Email = b.UserEmail,
                    Phone = b.UserPhone ?? "N/A"
                },
                Space = b.SpaceName,
                Start = TimeZoneInfo.ConvertTimeFromUtc(b.StartTime, istTimeZone),
                End = TimeZoneInfo.ConvertTimeFromUtc(b.EndTime, istTimeZone),
                Price = b.TotalAmount,
                Status = DetermineBookingStatus(b.BookingStatus, b.StartTime, b.EndTime),
                Vehicle = b.VehicleNumber ?? "N/A",
            }).ToList();

            return result;
        }

        private static string DetermineBookingStatus(string bookingStatus, DateTime startTime, DateTime endTime)
        {
            // Define IST timezone for comparison
            var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var nowIst = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istTimeZone);

            // Convert UTC times to IST for proper comparison
            var startTimeIst = TimeZoneInfo.ConvertTimeFromUtc(startTime, istTimeZone);
            var endTimeIst = TimeZoneInfo.ConvertTimeFromUtc(endTime, istTimeZone);

            // Cancelled and Completed should be shown as "past"
            if (bookingStatus == "Cancelled" || bookingStatus == "Completed")
                return "past";

            // Check time-based status
            if (nowIst > endTimeIst)
                return "past";

            if (bookingStatus != "Cancelled" && nowIst >= startTimeIst && nowIst <= endTimeIst)
                return "ongoing";

            if (bookingStatus == "Confirmed" && nowIst < startTimeIst)
                return "upcoming";

            // Default for pending or other statuses
            return "upcoming";
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync(int ownerId)
        {
            var totalSpaces = await _context.ParkingSpaces
                .Where(ps => ps.ParkingOwnerId == ownerId)
                .CountAsync();

            var occupiedSpaces = await _context.ParkingBookings
                .Where(b => b.ParkingOwnerId == ownerId &&
                           DateTime.UtcNow >= b.StartTime &&
                           DateTime.UtcNow <= b.EndTime)
                .CountAsync();

            var availableSpaces = totalSpaces - occupiedSpaces;

            var totalRevenue = await _context.ParkingBookings
                .Where(b => b.ParkingOwnerId == ownerId &&
                           (b.BookingStatus != "Cancelled"))
                .SumAsync(b => b.TotalAmount);

            var today = DateTime.UtcNow.Date;
            var todayRevenue = await _context.ParkingBookings
                .Where(b => b.ParkingOwnerId == ownerId &&
                           b.CreatedAt.Date == today &&
                           (b.BookingStatus != "Cancelled"))
                .SumAsync(b => b.TotalAmount);

            var firstDayOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            var monthlyRevenue = await _context.ParkingBookings
                .Where(b => b.ParkingOwnerId == ownerId &&
                           b.CreatedAt >= firstDayOfMonth &&
                           (b.BookingStatus != "Cancelled"))
                .SumAsync(b => b.TotalAmount);

            var totalBookings = await _context.ParkingBookings
                .Where(b => b.ParkingOwnerId == ownerId)
                .CountAsync();

            var activeBookings = await _context.ParkingBookings
                .Where(b => b.ParkingOwnerId == ownerId &&
                           b.BookingStatus != "Cancelled" &&
                           DateTime.UtcNow >= b.StartTime &&
                           DateTime.UtcNow <= b.EndTime)
                .CountAsync();

            return new DashboardStatsDto
            {
                TotalSlots = totalSpaces,
                AvailableSlots = availableSpaces,
                OccupiedSlots = occupiedSpaces,
                TotalRevenue = totalRevenue,
                TodayRevenue = todayRevenue,
                MonthlyRevenue = monthlyRevenue,
                TotalBookings = totalBookings,
                ActiveBookings = activeBookings
            };
        }

        public async Task<List<RecentBookingDto>> GetRecentBookingsAsync(int ownerId)
        {
            var recentBookings = await (from booking in _context.ParkingBookings
                                        join user in _context.Users on booking.UserId equals user.Id
                                        join parkingSpace in _context.ParkingSpaces on booking.ParkingSpaceId equals parkingSpace.Id
                                        where booking.ParkingOwnerId == ownerId
                                        orderby booking.CreatedAt descending
                                        select new
                                        {
                                            Id = booking.Id,
                                            Customer = user.FirstName + " " + user.LastName,
                                            Vehicle = booking.VehicleNumber,
                                            Slot = parkingSpace.Name,
                                            StartTime = booking.StartTime,
                                            EndTime = booking.EndTime,
                                            Amount = booking.TotalAmount,
                                            BookingStatus = booking.BookingStatus
                                        })
                                       .Take(10)
                                       .ToListAsync();

            var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            return recentBookings.Select(b => new RecentBookingDto
            {
                Id = b.Id.ToString(),
                Customer = b.Customer,
                Vehicle = b.Vehicle ?? "N/A",
                Slot = b.Slot,
                StartTime = TimeZoneInfo.ConvertTimeFromUtc(b.StartTime, istTimeZone).ToString("yyyy-MM-ddTHH:mm:ss"),
                EndTime = TimeZoneInfo.ConvertTimeFromUtc(b.EndTime, istTimeZone).ToString("yyyy-MM-ddTHH:mm:ss"),
                Amount = (int)b.Amount,
                Status = MapBookingStatus(b.BookingStatus)
            }).ToList();
        }

        private static string MapBookingStatus(string bookingStatus)
        {
            return bookingStatus.ToLower() switch
            {
                "confirmed" => "active",
                "completed" => "completed",
                "cancelled" => "cancelled",
                _ => "active"
            };
        }

    }
}