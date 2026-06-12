// Service/IService/IParkingOwnerService.cs
using ParkingLocator.DTOs;

namespace ParkingLocator.Service.IService
{
    public interface IParkingOwnerService
    {
        // =================== PARKING LOCATION METHODS ===================
        Task<IEnumerable<ParkingLocationResponseDto>> GetLocationsByOwnerIdAsync(int ownerId);
        Task<ParkingLocationResponseDto> GetLocationByIdAsync(int locationId, int ownerId);
        Task<ParkingLocationResponseDto> CreateLocationAsync(CreateParkingLocationDto createDto, int ownerId);
        Task<ParkingLocationResponseDto> UpdateLocationAsync(int locationId, UpdateParkingLocationDto updateDto, int ownerId);
        Task<bool> DeleteLocationAsync(int locationId, int ownerId);
        Task<ParkingLocationResponseDto?> ToggleLocationStatusAsync(int locationId, int ownerId);
        Task<bool> LocationExistsAsync(int locationId, int ownerId);

        // =================== PARKING SPACES METHODS ===================
        Task<IEnumerable<ParkingSpaceResponseDto>> GetParkingSpacesByOwnerIdAsync(int ownerId);
        Task<IEnumerable<ParkingSpaceResponseDto>> GetParkingSpacesByLocationIdAsync(int locationId, int ownerId);
        Task<ParkingSpaceResponseDto> GetParkingSpaceByIdAsync(int spaceId, int ownerId);
        Task<ParkingSpaceResponseDto> CreateParkingSpaceAsync(CreateParkingSpaceDto createDto, int ownerId);
        Task<ParkingSpaceResponseDto> UpdateParkingSpaceAsync(int spaceId, UpdateParkingSpaceDto updateDto, int ownerId);
        Task<bool> DeleteParkingSpaceAsync(int spaceId, int ownerId);
        Task<ParkingSpaceResponseDto?> ToggleParkingSpaceStatusAsync(int spaceId, int ownerId);

        Task<List<ParkingOwnerBookingResponseDto>> GetBookingsByOwnerIdAsync(int ownerId);

        // New methods for dashboard
        Task<DashboardStatsDto> GetDashboardStatsAsync(int ownerId);
        Task<List<RecentBookingDto>> GetRecentBookingsAsync(int ownerId);
    }
}