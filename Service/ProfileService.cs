using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using ParkingLocator.DTOs;
using ParkingLocator.Service.IService;
using SendGrid.Helpers.Errors.Model;

namespace ParkingLocator.Services
{
    public class ProfileService : IProfileService
    {
        private readonly AppDbContext _context;
        private readonly IFileUploadService _fileUploadService;

        public ProfileService(AppDbContext context, IFileUploadService fileUploadService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
        }

        // =================== PARKING OWNER PROFILE METHODS ===================

        public async Task<ProfileResponseDto> GetProfileAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("User not found");
            }

            return new ProfileResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                ProfilePictureUrl = user.ProfilePicURL,
                City = user.City,
                Address = user.Address,
                BusinessName = user.BusinessName,
                BusinessType = user.BusinessType,
                BusinessAddress = user.BusinessAddress,
                BusinessDescription = user.BusinessDescription,
                TotalSlots = user.TotalSlots,
                HourlyRate = user.HourlyRate,
                DailyRate = user.DailyRate,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        public async Task<ProfileResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto updateDto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("User not found");
            }

            // Update fields if provided
            if (!string.IsNullOrEmpty(updateDto.FirstName))
                user.FirstName = updateDto.FirstName;

            if (!string.IsNullOrEmpty(updateDto.LastName))
                user.LastName = updateDto.LastName;

            if (!string.IsNullOrEmpty(updateDto.Email))
            {
                // Check if email is already taken by another user
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == updateDto.Email && u.Id != userId);
                if (existingUser != null)
                {
                    throw new InvalidOperationException("Email is already in use");
                }
                user.Email = updateDto.Email;
            }

            if (!string.IsNullOrEmpty(updateDto.Phone))
                user.Phone = updateDto.Phone;

            if (updateDto.City != null)
                user.City = updateDto.City;

            if (updateDto.Address != null)
                user.Address = updateDto.Address;

            // Update parking owner specific fields if user is a parking owner
            if (user.IsParkingOwner)
            {
                if (updateDto.BusinessName != null)
                    user.BusinessName = updateDto.BusinessName;

                if (updateDto.BusinessType != null)
                    user.BusinessType = updateDto.BusinessType;

                if (updateDto.BusinessAddress != null)
                    user.BusinessAddress = updateDto.BusinessAddress;

                if (updateDto.BusinessDescription != null)
                    user.BusinessDescription = updateDto.BusinessDescription;

                if (updateDto.TotalSlots.HasValue)
                    user.TotalSlots = updateDto.TotalSlots;

                if (updateDto.HourlyRate.HasValue)
                    user.HourlyRate = updateDto.HourlyRate;

                if (updateDto.DailyRate.HasValue)
                    user.DailyRate = updateDto.DailyRate;
            }

            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetProfileAsync(userId);
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("User not found");
            }

            // Verify current password (you should use proper password hashing)
            if (changePasswordDto.CurrentPassword != user.Password)
            {
                throw new InvalidOperationException("Current password is incorrect");
            }

            user.Password = changePasswordDto.NewPassword;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> UpdateProfilePictureAsync(int userId, IFormFile profilePicture)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("User not found");
            }

            // Delete old profile picture if exists
            if (!string.IsNullOrEmpty(user.ProfilePicURL))
            {
                await _fileUploadService.DeleteProfilePictureAsync(user.ProfilePicURL);
            }

            // Upload new profile picture
            var profilePictureUrl = await _fileUploadService.UploadProfilePictureAsync(profilePicture, userId);

            // Update user record
            user.ProfilePicURL = profilePictureUrl;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return profilePictureUrl;
        }

        public async Task<bool> RemoveProfilePictureAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("User not found");
            }

            if (!string.IsNullOrEmpty(user.ProfilePicURL))
            {
                await _fileUploadService.DeleteProfilePictureAsync(user.ProfilePicURL);
                user.ProfilePicURL = null;
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        // =================== ADMIN PROFILE METHODS ===================

        public async Task<AdminProfileResponseDto> GetAdminProfileAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("Admin user not found");
            }

            if (!user.IsAdmin)
            {
                throw new InvalidOperationException("User is not an admin");
            }

            return new AdminProfileResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                ProfilePictureUrl = user.ProfilePicURL,
                City = user.City,
                Address = user.Address,
                AcceptTerms = user.AcceptTerms,
                AcceptPrivacy = user.AcceptPrivacy,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        public async Task<AdminProfileResponseDto> UpdateAdminProfileAsync(int userId, UpdateAdminProfileDto updateDto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("Admin user not found");
            }

            if (!user.IsAdmin)
            {
                throw new InvalidOperationException("User is not an admin");
            }

            // Update fields if provided
            if (!string.IsNullOrEmpty(updateDto.FirstName))
                user.FirstName = updateDto.FirstName;

            if (!string.IsNullOrEmpty(updateDto.LastName))
                user.LastName = updateDto.LastName;

            if (!string.IsNullOrEmpty(updateDto.Email))
            {
                // Check if email is already taken by another user
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == updateDto.Email && u.Id != userId);
                if (existingUser != null)
                {
                    throw new InvalidOperationException("Email is already in use");
                }
                user.Email = updateDto.Email;
            }

            if (!string.IsNullOrEmpty(updateDto.Phone))
                user.Phone = updateDto.Phone;

            if (updateDto.City != null)
                user.City = updateDto.City;

            if (updateDto.Address != null)
                user.Address = updateDto.Address;

            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetAdminProfileAsync(userId);
        }

        public async Task<bool> ChangeAdminPasswordAsync(int userId, AdminChangePasswordDto changePasswordDto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("Admin user not found");
            }

            if (!user.IsAdmin)
            {
                throw new InvalidOperationException("User is not an admin");
            }

            // Verify current password (assuming plain text for now, but should use hashing)
            if (user.Password != changePasswordDto.CurrentPassword)
            {
                throw new InvalidOperationException("Current password is incorrect");
            }

            // Update password (should hash in production)
            user.Password = changePasswordDto.NewPassword;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> UpdateAdminProfilePictureAsync(int userId, IFormFile profilePicture)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("Admin user not found");
            }

            if (!user.IsAdmin)
            {
                throw new InvalidOperationException("User is not an admin");
            }

            // Delete old profile picture if exists
            if (!string.IsNullOrEmpty(user.ProfilePicURL))
            {
                await _fileUploadService.DeleteProfilePictureAsync(user.ProfilePicURL);
            }

            // Upload new profile picture
            var profilePictureUrl = await _fileUploadService.UploadProfilePictureAsync(profilePicture, userId);

            // Update user record
            user.ProfilePicURL = profilePictureUrl;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return profilePictureUrl;
        }

        public async Task<bool> RemoveAdminProfilePictureAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("Admin user not found");
            }

            if (!user.IsAdmin)
            {
                throw new InvalidOperationException("User is not an admin");
            }

            if (!string.IsNullOrEmpty(user.ProfilePicURL))
            {
                await _fileUploadService.DeleteProfilePictureAsync(user.ProfilePicURL);
                user.ProfilePicURL = null;
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }


        /// <summary>Returns user profile data as DTO.</summary>
        public async Task<UserProfileResponseDto> GetUserProfileAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found");
            return new UserProfileResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                ProfilePictureUrl = user.ProfilePicURL,
                City = user.City,
                Address = user.Address,
                AcceptTerms = user.AcceptTerms,
                AcceptPrivacy = user.AcceptPrivacy,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        /// <summary>Updates user profile details with validation.</summary>
        public async Task<UserProfileResponseDto> UpdateUserProfileAsync(int userId, UpdateUserProfileDto updateDto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found");
            if (!string.IsNullOrEmpty(updateDto.FirstName)) user.FirstName = updateDto.FirstName;
            if (!string.IsNullOrEmpty(updateDto.LastName)) user.LastName = updateDto.LastName;

            if (!string.IsNullOrEmpty(updateDto.Email))
            {
                bool emailExists = await _context.Users.AnyAsync(u => u.Email == updateDto.Email && u.Id != userId);
                if (emailExists)
                    throw new InvalidOperationException("Email is already in use");

                user.Email = updateDto.Email;
            }

            if (!string.IsNullOrEmpty(updateDto.Phone)) user.Phone = updateDto.Phone;
            if (updateDto.City != null) user.City = updateDto.City;
            if (updateDto.Address != null) user.Address = updateDto.Address;

            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return await GetUserProfileAsync(userId);
        }

        /// <summary>Changes user's password after validation.</summary>
        public async Task<bool> ChangeUserPasswordAsync(int userId, UserChangePasswordDto changePasswordDto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found");

            if (user.Password != changePasswordDto.CurrentPassword)
                throw new InvalidOperationException("Current password is incorrect");

            user.Password = changePasswordDto.NewPassword;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>Uploads or replaces user's profile picture.</summary>
        public async Task<string> UpdateUserProfilePictureAsync(int userId, IFormFile profilePicture)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found");

            if (!string.IsNullOrEmpty(user.ProfilePicURL))
            {
                await _fileUploadService.DeleteProfilePictureAsync(user.ProfilePicURL);
            }

            var newProfilePicUrl = await _fileUploadService.UploadProfilePictureAsync(profilePicture, userId);
            user.ProfilePicURL = newProfilePicUrl;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return newProfilePicUrl;
        }

        /// <summary>Deletes the user's current profile picture if present.</summary>
        public async Task<bool> DeleteUserProfilePictureAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found");

            if (!string.IsNullOrEmpty(user.ProfilePicURL))
            {
                await _fileUploadService.DeleteProfilePictureAsync(user.ProfilePicURL);
                user.ProfilePicURL = null;
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}