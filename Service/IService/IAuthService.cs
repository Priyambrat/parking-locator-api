using ParkingLocator.DTOs;
using ParkingLocator.Model;

namespace ParkingLocator.Service.IService
{
    public interface IAuthService
    {
        /// <summary>
        /// Universal registration method for all user types
        /// </summary>
        Task<LoginResponseDto> RegisterAsync(UnifiedRegistrationDto registrationDto);

        /// <summary>
        /// Universal login method for all user types
        /// </summary>
        Task<LoginResponseDto> LoginAsync(LoginDto loginDto);

        /// <summary>
        /// Forgot password functionality
        /// </summary>
        Task<object> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto);

        /// <summary>
        /// Validate user credentials
        /// </summary>
        Task<UserResponseDto?> ValidateUserAsync(string email, string password);

        /// <summary>
        /// Check if email already exists
        /// </summary>
        Task<bool> EmailExistsAsync(string email);

    }
}
