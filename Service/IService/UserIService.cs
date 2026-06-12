// Add these methods to your existing IUserService interface

using ParkingLocator.DTOs;
using ParkingLocator.Model;
using ParkingLocator.Models;

namespace ParkingLocator.Services
{
    public interface IUserService
    {
        Task<bool> DeleteUserAsync(int? userId);

        // For Find Parking Location
        Task<List<ParkingLocationsResponseDto>> GetAllLocationsAsync();
        Task<List<ParkingSpaceResponseDto>> GetParkingSpacesByLocationIdAsync(int locationId);

        // Booking methods
        Task<BookingResponseDto> CreateBookingAsync(int userId, CreateBookingDto createBookingDto);
        Task<List<BookingResponseDto>> GetUserBookingsAsync(int userId);
        Task<BookingResponseDto> GetBookingByIdAsync(int userId, int bookingId);
        Task<BookingResponseDto> UpdateBookingStatusAsync(int userId, int bookingId, UpdateBookingStatusDto updateStatusDto);
        Task<bool> CancelBookingAsync(int userId, int bookingId);
        Task<bool> CheckParkingSpaceAvailabilityAsync(int parkingSpaceId, DateTime startTime, DateTime endTime);
        Task<bool> AddToFavoritesAsync(int userId, int locationId);
        Task<bool> RemoveFromFavoritesAsync(int userId, int locationId);
        Task<List<FavoriteLocationDto>> GetUserFavoriteLocationsAsync(int userId);
        Task<bool> IsLocationInFavoritesAsync(int userId, int locationId);
    }
}