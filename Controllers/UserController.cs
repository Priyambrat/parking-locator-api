using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingLocator.DTOs;
using ParkingLocator.Service.IService;
using ParkingLocator.Services;
using System.Security.Claims;

namespace ParkingLocator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IProfileService _profileService;

        public UserController(IUserService userService, IProfileService profileService)
        {
            _userService = userService;
            _profileService = profileService;
        }

        // Helper method to get user ID from JWT token
        private int? GetUserId()
        {
            // Check if user is authenticated
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return null;
            }

            // Check if user has parking owner role (case-insensitive)
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(userRole) ||
                !userRole.Equals("User", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            // Get parking owner ID from claims
            var userIdClaim = User.FindFirst("UserId")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                return userId;
            }
            return null;
        }

        // =================== USER PROFILE MANAGEMENT ENDPOINTS ===================

        /// <summary>
        /// GET /api/user/profile
        /// Get current user's profile information
        /// </summary>
        [HttpGet("profile")]
        public async Task<IActionResult> GetUserProfile()
        {
            try
            {
                var userId = GetUserId(); // Implement this method similar to GetAdminId()
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }

                var profile = await _profileService.GetUserProfileAsync(userId.Value);
                return Ok(new { message = "User profile retrieved successfully", data = profile });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving user profile", error = ex.Message });
            }
        }

        /// <summary>
        /// PUT /api/user/profile
        /// Update user's profile information
        /// </summary>
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateUserProfile([FromBody] UpdateUserProfileDto updateProfileDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userId = GetUserId();
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }

                var updatedProfile = await _profileService.UpdateUserProfileAsync(userId.Value, updateProfileDto);
                return Ok(new { message = "User profile updated successfully", data = updatedProfile });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating user profile", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/user/profile/picture
        /// Upload or update user profile picture
        /// </summary>
        [HttpPost("profile/picture")]
        public async Task<IActionResult> UploadUserProfilePicture([FromForm] UserProfilePictureUploadDto dto)
        {
            try
            {
                if (dto.ProfilePicture == null || dto.ProfilePicture.Length == 0)
                {
                    return BadRequest(new { message = "Please select a profile picture to upload" });
                }

                var userId = GetUserId();
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }

                var profilePictureUrl = await _profileService.UpdateUserProfilePictureAsync(userId.Value, dto.ProfilePicture);
                return Ok(new
                {
                    message = "User profile picture uploaded successfully",
                    data = new { profilePictureUrl }
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error uploading user profile picture", error = ex.Message });
            }
        }

        /// <summary>
        /// DELETE /api/user/profile/picture
        /// Remove user profile picture
        /// </summary>
        [HttpDelete("profile/picture")]
        public async Task<IActionResult> RemoveUserProfilePicture()
        {
            try
            {
                var userId = GetUserId();
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }

                var removed = await _profileService.DeleteUserProfilePictureAsync(userId.Value);
                if (removed)
                {
                    return Ok(new { message = "User profile picture removed successfully" });
                }
                else
                {
                    return NotFound(new { message = "No profile picture found to remove" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error removing user profile picture", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/user/profile/change-password
        /// Change password for user
        /// </summary>
        [HttpPost("profile/change-password")]
        public async Task<IActionResult> ChangeUserPassword([FromBody] UserChangePasswordDto changePasswordDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userId = GetUserId();
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }

                var success = await _profileService.ChangeUserPasswordAsync(userId.Value, changePasswordDto);
                if (success)
                {
                    return Ok(new { message = "User password changed successfully" });
                }
                else
                {
                    return BadRequest(new { message = "Failed to change password" });
                }
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error changing user password", error = ex.Message });
            }
        }

        [HttpDelete()]
        public async Task<IActionResult> DeleteUser()
        {
            try
            {
                var userId = GetUserId();

                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }

                var result = await _userService.DeleteUserAsync(userId);
                if (!result)
                    return NotFound(new { message = "User not found or already deleted." });

                return Ok(new { message = "User deleted successfully." });
            }
            catch (Exception ex)
            {
                // Log error if needed
                return StatusCode(500, new { message = "An error occurred while deleting the user.", details = ex.Message });
            }
        }

        // For Find Parking Location

        [HttpGet("parking-locations")]
        public async Task<ActionResult<List<ParkingLocationsResponseDto>>> GetAllParkingLocations()
        {
            var locations = await _userService.GetAllLocationsAsync();
            return Ok(locations);
        }

        [HttpGet("by-location/{locationId}")]
        public async Task<IActionResult> GetByLocationId(int locationId)
        {
            var result = await _userService.GetParkingSpacesByLocationIdAsync(locationId);
            if (result == null || !result.Any())
            {
                return NotFound("No parking spaces found for this location.");
            }
            return Ok(result);
        }
        // =================== BOOKING MANAGEMENT ENDPOINTS ===================

        /// <summary>
        /// POST /api/user/bookings
        /// Create a new parking booking
        /// </summary>
        [HttpPost("bookings")]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto createBookingDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userId = GetUserId();
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }

                var booking = await _userService.CreateBookingAsync(userId.Value, createBookingDto);
                return Ok(new { message = "Booking created successfully", data = booking });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating booking", error = ex.Message });
            }
        }

        /// <summary>
        /// GET /api/user/bookings
        /// Get user's bookings with filtering and pagination
        /// </summary>
        [HttpGet("bookings")]
        public async Task<IActionResult> GetUserBookings()
        {
            try
            {
                var userId = GetUserId();
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }

                var bookings = await _userService.GetUserBookingsAsync(userId.Value);
                return Ok(new { message = "Bookings retrieved successfully", data = bookings });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving bookings", error = ex.Message });
            }
        }

        /// <summary>
        /// GET /api/user/bookings/{bookingId}
        /// Get specific booking details
        /// </summary>
        [HttpGet("bookings/{bookingId}")]
        public async Task<IActionResult> GetBookingById(int bookingId)
        {
            try
            {
                var userId = GetUserId();
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }

                var booking = await _userService.GetBookingByIdAsync(userId.Value, bookingId);
                return Ok(new { message = "Booking retrieved successfully", data = booking });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving booking", error = ex.Message });
            }
        }

        /// <summary>
        /// PUT /api/user/bookings/{bookingId}/status
        /// Update booking status
        /// </summary>
        [HttpPut("bookings/{bookingId}/status")]
        public async Task<IActionResult> UpdateBookingStatus(int bookingId, [FromBody] UpdateBookingStatusDto updateStatusDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userId = GetUserId();
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }

                var booking = await _userService.UpdateBookingStatusAsync(userId.Value, bookingId, updateStatusDto);
                return Ok(new { message = "Booking status updated successfully", data = booking });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating booking status", error = ex.Message });
            }
        }

        /// <summary>
        /// DELETE /api/user/bookings/{bookingId}
        /// Cancel a booking
        /// </summary>
        [HttpDelete("bookings/{bookingId}")]
        public async Task<IActionResult> CancelBooking(int bookingId)
        {
            try
            {
                var userId = GetUserId();
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }

                var result = await _userService.CancelBookingAsync(userId.Value, bookingId);
                if (!result)
                {
                    return NotFound(new { message = "Booking not found" });
                }

                return Ok(new { message = "Booking cancelled successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error cancelling booking", error = ex.Message });
            }
        }

        /// <summary>
        /// GET /api/user/parking-spaces/{parkingSpaceId}/availability
        /// Check parking space availability for given time slot
        /// </summary>
        [HttpGet("parking-spaces/{parkingSpaceId}/availability")]
        public async Task<IActionResult> CheckParkingSpaceAvailability(int parkingSpaceId, [FromQuery] DateTime startTime, [FromQuery] DateTime endTime)
        {
            try
            {
                if (startTime >= endTime)
                {
                    return BadRequest(new { message = "Start time must be before end time" });
                }

                if (startTime <= DateTime.UtcNow)
                {
                    return BadRequest(new { message = "Start time must be in the future" });
                }

                var isAvailable = await _userService.CheckParkingSpaceAvailabilityAsync(parkingSpaceId, startTime, endTime);
                return Ok(new
                {
                    message = "Availability checked successfully",
                    data = new
                    {
                        parkingSpaceId,
                        startTime,
                        endTime,
                        isAvailable
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error checking availability", error = ex.Message });
            }
        }

        // Add these methods to your UserController
        [HttpPost("favorites")]
        public async Task<IActionResult> AddToFavorites([FromBody] AddFavoriteRequestDto request)
        {
            try
            {
                var userId = GetUserId(); // Your method to get current user ID
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }

                await _userService.AddToFavoritesAsync(userId.Value, request.LocationId);

                return Ok(new { message = "Location added to favorites successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error adding to favorites", error = ex.Message });
            }
        }

        [HttpDelete("favorites/{locationId}")]
        public async Task<IActionResult> RemoveFromFavorites(int locationId)
        {
            try
            {
                var userId = GetUserId();

                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }


                await _userService.RemoveFromFavoritesAsync(userId.Value, locationId);

                return Ok(new { message = "Location removed from favorites successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error removing from favorites", error = ex.Message });
            }
        }

        [HttpGet("favorites")]
        public async Task<IActionResult> GetFavoriteLocations()
        {
            try
            {
                var userId = GetUserId();
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }


                var favorites = await _userService.GetUserFavoriteLocationsAsync(userId.Value);

                return Ok(new
                {
                    message = "Favorite locations retrieved successfully",
                    data = favorites
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving favorites", error = ex.Message });
            }
        }

        [HttpGet("favorites/{locationId}/check")]
        public async Task<IActionResult> IsLocationFavorite(int locationId)
        {
            try
            {
                var userId = GetUserId();
                if (userId == null)
                {
                    return Unauthorized(new { message = "Invalid user token" });
                }


                var isFavorite = await _userService.IsLocationInFavoritesAsync(userId.Value, locationId);

                return Ok(new
                {
                    message = "Favorite status checked successfully",
                    data = new { locationId, isFavorite }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error checking favorite status", error = ex.Message });
            }
        }
    }
}