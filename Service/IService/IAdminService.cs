// Service/IService/IAdminService.cs
using ParkingLocator.DTOs;

namespace ParkingLocator.Service.IService
{
    public interface IAdminService
    {
        /// <summary>
        /// Get all parking owners for admin component
        /// </summary>
        Task<List<ParkingOwnerResponseDto>> GetAllParkingOwnersAsync();

        /// <summary>
        /// Update parking owner details
        /// </summary>
        Task<ParkingOwnerResponseDto?> UpdateParkingOwnerAsync(int id, UpdateParkingOwnerDto updateDto);

        /// <summary>
        /// Delete parking owner
        /// </summary>
        Task<bool> DeleteParkingOwnerAsync(int id);

        /// <summary>
        /// Update parking owner status (active/inactive)
        /// </summary>
        Task<ParkingOwnerResponseDto?> UpdateParkingOwnerStatusAsync(int id, string status);


        // =================== USERS MANAGEMENT ===================

        /// <summary>
        /// Get all regular users for admin component
        /// </summary>
        Task<List<UserResponseDto>> GetAllUsersAsync();

        /// <summary>
        /// Update user details
        /// </summary>
        Task<UserResponseDto?> UpdateUserAsync(int id, UpdateUserDto updateDto);

        /// <summary>
        /// Delete user
        /// </summary>
        Task<bool> DeleteUserAsync(int id);

        /// <summary>
        /// Update user status (active/inactive)
        /// </summary>
        Task<UserResponseDto?> UpdateUserStatusAsync(int id, string status);

        Task<int> GetTotalBookingsAsync();
        Task<string> GetTotalRevenueAsync();

        Task<object> GetUserRegistrationChartAsync(int months = 6);

        Task<object> GetRevenueChartAsync(int months = 6);

        Task<object> GetBookingStatusChartAsync();

        Task<object> GetParkingUtilizationChartAsync();
    }
}