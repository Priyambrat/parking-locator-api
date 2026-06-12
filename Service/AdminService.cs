// Service/AdminService.cs
using Microsoft.EntityFrameworkCore;
using ParkingLocator.DTOs;
using ParkingLocator.Models;
using ParkingLocator.Service.IService;

namespace ParkingLocator.Service
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AdminService> _logger;

        public AdminService(AppDbContext context, ILogger<AdminService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ParkingOwnerResponseDto>> GetAllParkingOwnersAsync()
        {
            var parkingOwners = await _context.Users
                .Where(u => u.Role == "parkingowner")
                .OrderBy(u => u.FirstName)
                .ToListAsync();

            return parkingOwners.Select(owner => new ParkingOwnerResponseDto
            {
                Id = owner.Id,
                Name = $"{owner.FirstName} {owner.LastName}",
                FirstName = owner.FirstName,
                LastName = owner.LastName,
                Email = owner.Email,
                Phone = owner.Phone,
                BusinessName = owner.BusinessName ?? "",
                BusinessType = owner.BusinessType ?? "",
                BusinessAddress = owner.BusinessAddress ?? "",
                BusinessDescription = owner.BusinessDescription ?? "",
                Location = owner.BusinessAddress ?? "", // For filtering in component
                TotalSlots = owner.TotalSlots ?? 0,
                HourlyRate = owner.HourlyRate ?? 0,
                DailyRate = owner.DailyRate ?? 0,
                Status = owner.IsActive ? "active" : "inactive",
                CreatedAt = owner.CreatedAt,
                UpdatedAt = owner.UpdatedAt
            }).ToList();
        }

        public async Task<ParkingOwnerResponseDto?> UpdateParkingOwnerAsync(int id, UpdateParkingOwnerDto updateDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == "parkingowner");

            if (user == null)
                return null;

            // Check email uniqueness (excluding current user)
            if (await _context.Users.AnyAsync(u => u.Email == updateDto.Email.ToLower() && u.Id != id))
            {
                throw new InvalidOperationException("Email is already in use by another user");
            }

            // Update user details
            user.FirstName = updateDto.FirstName;
            user.LastName = updateDto.LastName;
            user.Email = updateDto.Email.ToLower();
            user.Phone = updateDto.Phone;
            user.BusinessName = updateDto.BusinessName;
            user.BusinessType = updateDto.BusinessType;
            user.BusinessAddress = updateDto.BusinessAddress;
            user.BusinessDescription = updateDto.BusinessDescription;
            user.TotalSlots = updateDto.TotalSlots;
            user.HourlyRate = updateDto.HourlyRate;
            user.DailyRate = updateDto.DailyRate;
            user.IsActive = updateDto.Status.ToLower() == "active";
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin updated parking owner: {Id}", id);

            // Return updated data
            return new ParkingOwnerResponseDto
            {
                Id = user.Id,
                Name = $"{user.FirstName} {user.LastName}",
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                BusinessName = user.BusinessName ?? "",
                BusinessType = user.BusinessType ?? "",
                BusinessAddress = user.BusinessAddress ?? "",
                BusinessDescription = user.BusinessDescription ?? "",
                Location = user.BusinessAddress ?? "",
                TotalSlots = user.TotalSlots ?? 0,
                HourlyRate = user.HourlyRate ?? 0,
                DailyRate = user.DailyRate ?? 0,
                Status = user.IsActive ? "active" : "inactive",
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        public async Task<bool> DeleteParkingOwnerAsync(int id)
        {
            var user = await _context.Users
                .Include(u => u.ParkingSpaces)
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == "parkingowner");

            if (user == null)
                return false;

            // Check if parking owner has active parking spaces
            if (user.ParkingSpaces?.Any(ps => ps.Status == "occupied") == true)
            {
                throw new InvalidOperationException("Cannot delete parking owner with occupied parking spaces");
            }

            // Delete associated parking spaces first
            if (user.ParkingSpaces?.Any() == true)
            {
                _context.ParkingSpaces.RemoveRange(user.ParkingSpaces);
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin deleted parking owner: {Id}", id);

            return true;
        }

        public async Task<ParkingOwnerResponseDto?> UpdateParkingOwnerStatusAsync(int id, string status)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == "parkingowner");

            if (user == null)
                return null;

            // Update status
            user.IsActive = status.ToLower() == "active";
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin updated parking owner {Id} status to {Status}", id, status);

            // Return updated data
            return new ParkingOwnerResponseDto
            {
                Id = user.Id,
                Name = $"{user.FirstName} {user.LastName}",
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                BusinessName = user.BusinessName ?? "",
                BusinessType = user.BusinessType ?? "",
                BusinessAddress = user.BusinessAddress ?? "",
                BusinessDescription = user.BusinessDescription ?? "",
                Location = user.BusinessAddress ?? "",
                TotalSlots = user.TotalSlots ?? 0,
                HourlyRate = user.HourlyRate ?? 0,
                DailyRate = user.DailyRate ?? 0,
                Status = user.IsActive ? "active" : "inactive",
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }


        // =================== USERS MANAGEMENT ===================

        public async Task<List<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Where(u => u.Role == "user")
                .OrderBy(u => u.FirstName)
                .ToListAsync();

            return users.Select(user => new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                City = user.City,
                Address = user.Address,
                Status = user.IsActive ? "active" : "inactive", // Add this
                CreatedAt = user.CreatedAt
            }).ToList();
        }

        public async Task<UserResponseDto?> UpdateUserAsync(int id, UpdateUserDto updateDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == "user");

            if (user == null)
                return null;

            // Check email uniqueness (excluding current user)
            if (await _context.Users.AnyAsync(u => u.Email == updateDto.Email.ToLower() && u.Id != id))
            {
                throw new InvalidOperationException("Email is already in use by another user");
            }

            user.FirstName = updateDto.FirstName;
            user.LastName = updateDto.LastName;
            user.Email = updateDto.Email.ToLower();
            user.Phone = updateDto.Phone;
            user.City = updateDto.City;
            user.Address = updateDto.Address;
            user.IsActive = updateDto.Status.ToLower() == "active";
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin updated user: {Id}", id);

            return new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                City = user.City ?? "",
                Address = user.Address ?? "",
                Role = user.Role,
                Status = user.IsActive ? "active" : "inactive",
                CreatedAt = user.CreatedAt,
            };
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == "user");

            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin deleted user: {Id}", id);

            return true;
        }

        public async Task<UserResponseDto?> UpdateUserStatusAsync(int id, string status)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == "user");

            if (user == null)
                return null;

            user.IsActive = status.ToLower() == "active";
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin updated user {Id} status to {Status}", id, status);

            return new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                City = user.City ?? "",
                Address = user.Address ?? "",
                Role = user.Role,
                Status = user.IsActive ? "active" : "inactive",
                CreatedAt = user.CreatedAt,
            };
        }

        public async Task<int> GetTotalBookingsAsync()
        {
            return await _context.ParkingBookings.CountAsync();
        }

        public async Task<string> GetTotalRevenueAsync()
        {
            var totalRevenue = await _context.ParkingBookings
                .Where(b => b.BookingStatus != BookingStatus.Cancelled)
                .SumAsync(b => b.TotalAmount);

            return totalRevenue.ToString("N0");
        }

        public async Task<object> GetUserRegistrationChartAsync(int months = 6)
        {
            var endDate = DateTime.UtcNow;
            var startDate = endDate.AddMonths(-months + 1).Date;

            var registrations = await _context.Users
                .Where(u => u.Role.ToLower() == "user" && u.CreatedAt >= startDate)
                .GroupBy(u => new {
                    Year = u.CreatedAt.Year,
                    Month = u.CreatedAt.Month
                })
                .Select(g => new {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();

            var labels = new List<string>();
            var data = new List<int>();

            for (int i = months - 1; i >= 0; i--)
            {
                var date = endDate.AddMonths(-i);
                var monthLabel = date.ToString("MMM");
                labels.Add(monthLabel);

                // Find registration count for this month
                var count = registrations.FirstOrDefault(r =>
                    r.Year == date.Year && r.Month == date.Month)?.Count ?? 0;
                data.Add(count);
            }

            return new
            {
                labels = labels,
                datasets = new[]
                {
                    new
                    {
                        label = "New Users",
                        data = data,
                        borderColor = "#3b82f6",
                        backgroundColor = "rgba(59, 130, 246, 0.1)",
                        tension = 0.4
                    }
                }
            };
        }

        public async Task<object> GetRevenueChartAsync(int months = 6)
        {
            var currentDate = DateTime.UtcNow;
            var startDate = new DateTime(currentDate.Year, currentDate.Month, 1).AddMonths(-(months - 1));

            var revenues = await _context.ParkingBookings
                .Where(b => b.BookingStatus != BookingStatus.Cancelled && b.CreatedAt >= startDate)
                .GroupBy(b => new {
                    Year = b.CreatedAt.Year,
                    Month = b.CreatedAt.Month
                })
                .Select(g => new {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalRevenue = g.Sum(b => b.TotalAmount)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();

            // Generate labels for the last 'months' months including current month
            var labels = new List<string>();
            var data = new List<decimal>();

            for (int i = months - 1; i >= 0; i--)
            {
                var date = new DateTime(currentDate.Year, currentDate.Month, 1).AddMonths(-i);
                var monthLabel = date.ToString("MMM"); // Jan, Feb, Mar, etc.
                labels.Add(monthLabel);

                // Find revenue for this month
                var revenue = revenues.FirstOrDefault(r =>
                    r.Year == date.Year && r.Month == date.Month)?.TotalRevenue ?? 0;
                data.Add(revenue);
            }

            return new
            {
                labels = labels,
                datasets = new[]
                {
                    new
                    {
                        label = "Revenue",
                        data = data,
                        backgroundColor = "#10b981"
                    }
                }
            };
        }

        public async Task<object> GetBookingStatusChartAsync()
        {
            // Get all bookings grouped by status
            var bookingStats = await _context.ParkingBookings
                .GroupBy(b => b.BookingStatus)
                .Select(g => new {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            // Calculate total for percentage calculation (optional)
            var totalBookings = bookingStats.Sum(b => b.Count);

            // Map database statuses to display labels and colors
            var statusMapping = new Dictionary<string, (string Label, string Color)>
            {
                { "Completed", ("Completed", "#10b981") },
                { "completed", ("Completed", "#10b981") },
                { "Confirmed", ("Active", "#3b82f6") },
                { "confirmed", ("Active", "#3b82f6") },
                { "Pending", ("Completed", "#3b82f6") },
                { "pending", ("Completed", "#3b82f6") },
                { "Cancelled", ("Cancelled", "#ef4444") },
                { "cancelled", ("Cancelled", "#ef4444") },
                { "Canceled", ("Cancelled", "#ef4444") },
                { "canceled", ("Cancelled", "#ef4444") }
            };

                    // Group similar statuses together
                    var groupedData = new Dictionary<string, int>
            {
                { "Completed", 0 },
                { "Active", 0 },
                { "Cancelled", 0 }
            };

            foreach (var stat in bookingStats)
            {
                if (statusMapping.ContainsKey(stat.Status))
                {
                    var mappedLabel = statusMapping[stat.Status].Label;
                    groupedData[mappedLabel] += stat.Count;
                }
                else
                {
                    // Handle unknown statuses - add them as "Active" by default
                    groupedData["Active"] += stat.Count;
                }
            }

            // Prepare final data
            var labels = new List<string>();
            var data = new List<int>();
            var backgroundColor = new List<string>();

            // Add only categories that have data
            if (groupedData["Completed"] > 0)
            {
                labels.Add("Completed");
                data.Add(groupedData["Completed"]);
                backgroundColor.Add("#10b981");
            }

            if (groupedData["Active"] > 0)
            {
                labels.Add("Active");
                data.Add(groupedData["Active"]);
                backgroundColor.Add("#3b82f6");
            }

            if (groupedData["Cancelled"] > 0)
            {
                labels.Add("Cancelled");
                data.Add(groupedData["Cancelled"]);
                backgroundColor.Add("#ef4444");
            }

            // If no data, return default structure
            if (labels.Count == 0)
            {
                labels = new List<string> { "No Data" };
                data = new List<int> { 1 };
                backgroundColor = new List<string> { "#e5e7eb" };
            }

            return new
            {
                labels = labels,
                datasets = new[]
                {
                    new
                    {
                        data = data,
                        backgroundColor = backgroundColor
                    }
                }
            };
        }


        public async Task<object> GetParkingUtilizationChartAsync()
        {
            var currentTime = DateTime.UtcNow;

            // Get all parking spaces
            var allSpaces = await _context.ParkingSpaces.CountAsync();

            if (allSpaces == 0)
            {
                return new
                {
                    labels = new[] { "No Spaces" },
                    datasets = new[]
                    {
                new
                {
                    data = new[] { 1 },
                    backgroundColor = new[] { "#e5e7eb" }
                }
            }
                };
            }

            // Get currently occupied spaces (confirmed bookings that are active right now)
            var occupiedSpaces = await _context.ParkingBookings
                .Where(b => b.BookingStatus != BookingStatus.Cancelled &&
                           b.StartTime <= currentTime &&
                           b.EndTime >= currentTime)
                .Select(b => b.ParkingSpaceId)
                .Distinct()
                .CountAsync();

            // Get reserved spaces (confirmed bookings that start in the future)
            var reservedSpaces = await _context.ParkingBookings
                .Where(b => b.BookingStatus != BookingStatus.Cancelled &&
                           b.StartTime > currentTime)
                .Select(b => b.ParkingSpaceId)
                .Distinct()
                .CountAsync();

            // Get spaces that are marked as unavailable in ParkingSpace table
            var unavailableSpaces = await _context.ParkingSpaces
                .Where(s => s.Status.ToLower() == "unavailable")
                .CountAsync();

            // Calculate available spaces
            // Available = Total - Occupied - Reserved - Unavailable
            var availableSpaces = allSpaces - occupiedSpaces - reservedSpaces - unavailableSpaces;

            // Ensure no negative values
            if (availableSpaces < 0) availableSpaces = 0;

            // Prepare chart data - only include categories with data > 0
            var labels = new List<string>();
            var data = new List<int>();
            var backgroundColor = new List<string>();

            if (occupiedSpaces > 0)
            {
                labels.Add("Occupied");
                data.Add(occupiedSpaces);
                backgroundColor.Add("#ef4444"); // Red
            }

            if (availableSpaces > 0)
            {
                labels.Add("Available");
                data.Add(availableSpaces);
                backgroundColor.Add("#10b981"); // Green
            }

            if (reservedSpaces > 0)
            {
                labels.Add("Reserved");
                data.Add(reservedSpaces);
                backgroundColor.Add("#f59e0b"); // Orange/Yellow
            }

            if (unavailableSpaces > 0)
            {
                labels.Add("Unavailable");
                data.Add(unavailableSpaces);
                backgroundColor.Add("#6b7280"); // Gray
            }

            if (labels.Count == 0)
            {
                labels.Add("Available");
                data.Add(allSpaces);
                backgroundColor.Add("#10b981");
            }

            return new
            {
                labels = labels,
                datasets = new[]
                {
                    new
                    {
                        data = data,
                        backgroundColor = backgroundColor
                    }
                }
            };
        }


    }
}