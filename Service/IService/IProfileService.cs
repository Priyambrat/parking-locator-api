using ParkingLocator.DTOs;

namespace ParkingLocator.Service.IService
{
    public interface IProfileService
    {
        // =================== PARKING OWNER PROFILE METHODS ===================
        Task<ProfileResponseDto> GetProfileAsync(int userId);
        Task<ProfileResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto updateDto);
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
        Task<string> UpdateProfilePictureAsync(int userId, IFormFile profilePicture);
        Task<bool> RemoveProfilePictureAsync(int userId);

        // =================== ADMIN PROFILE METHODS ===================
        Task<AdminProfileResponseDto> GetAdminProfileAsync(int userId);
        Task<AdminProfileResponseDto> UpdateAdminProfileAsync(int userId, UpdateAdminProfileDto updateDto);
        Task<bool> ChangeAdminPasswordAsync(int userId, AdminChangePasswordDto changePasswordDto);
        Task<string> UpdateAdminProfilePictureAsync(int userId, IFormFile profilePicture);
        Task<bool> RemoveAdminProfilePictureAsync(int userId);

        // =================== USER PROFILE METHODS ===================
        Task<UserProfileResponseDto> GetUserProfileAsync(int userId);
        Task<UserProfileResponseDto> UpdateUserProfileAsync(int userId, UpdateUserProfileDto dto);
        Task<string> UpdateUserProfilePictureAsync(int userId, IFormFile profilePicture);
        Task<bool> DeleteUserProfilePictureAsync(int userId);
        Task<bool> ChangeUserPasswordAsync(int userId, UserChangePasswordDto dto);
    }
}
