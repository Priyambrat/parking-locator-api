// Controllers/ParkingOwnerController.cs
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
    [Authorize(Roles = "ParkingOwner")]
    public class ParkingOwnerController : ControllerBase
    {
        private readonly IParkingOwnerService _parkingOwnerService;
        private readonly IProfileService _profileService;
        public ParkingOwnerController(IParkingOwnerService parkingOwnerService, IProfileService profileService)
        {
            _parkingOwnerService = parkingOwnerService;
            _profileService = profileService;
        }

        // Helper method to get parking owner ID from JWT token 
        private int? GetParkingOwnerId()
        {
            // Check if user is authenticated
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return null;
            }

            // Check if user has parking owner role (case-insensitive)
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(userRole) ||
                !userRole.Equals("ParkingOwner", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            // Get parking owner ID from claims
            var userIdClaim = User.FindFirst("ParkingOwnerId")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int ownerId))
            {
                return ownerId;
            }
            return null;
        }

        // =================== DEBUG ENDPOINT ===================

        /// <summary>
        /// GET /api/parkingowner/debug-auth
        /// Debug endpoint to check authentication and claims
        /// </summary>
        [HttpGet("debug-auth")]
        public IActionResult DebugAuth()
        {
            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            var isAuthenticated = User.Identity?.IsAuthenticated ?? false;
            var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var parkingOwnerId = User.FindFirst("ParkingOwnerId")?.Value;

            return Ok(new
            {
                AuthHeader = authHeader,
                IsAuthenticated = isAuthenticated,
                Role = role,
                ParkingOwnerId = parkingOwnerId,
                AllClaims = claims,
                UserIdentityName = User.Identity?.Name
            });
        }

        // =================== PARKING LOCATIONS CRUD ===================

        /// <summary>
        /// GET /api/parkingowner/locations
        /// Get all parking locations for the authenticated parking owner
        /// </summary>
        [HttpGet("locations")]
        public async Task<IActionResult> GetParkingLocations()
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var locations = await _parkingOwnerService.GetLocationsByOwnerIdAsync(ownerId.Value);
                return Ok(new { data = locations });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving parking locations", error = ex.Message });
            }
        }

        /// <summary>
        /// GET /api/parkingowner/locations/{id}
        /// Get a specific parking location by ID
        /// </summary>
        [HttpGet("locations/{id}")]
        public async Task<IActionResult> GetParkingLocation(int id)
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var location = await _parkingOwnerService.GetLocationByIdAsync(id, ownerId.Value);
                return Ok(new { data = location });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving parking location", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/parkingowner/locations
        /// Create a new parking location
        /// </summary>
        [HttpPost("locations")]
        public async Task<IActionResult> CreateParkingLocation([FromBody] CreateParkingLocationDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var createdLocation = await _parkingOwnerService.CreateLocationAsync(createDto, ownerId.Value);
                return CreatedAtAction(
                    nameof(GetParkingLocation),
                    new { id = createdLocation.Id },
                    new { message = "Parking location created successfully", data = createdLocation });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating parking location", error = ex.Message });
            }
        }

        /// <summary>
        /// PUT /api/parkingowner/locations/{id}
        /// Update parking location details
        /// </summary>
        [HttpPut("locations/{id}")]
        public async Task<IActionResult> UpdateParkingLocation(int id, [FromBody] UpdateParkingLocationDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var result = await _parkingOwnerService.UpdateLocationAsync(id, updateDto, ownerId.Value);
                return Ok(new { message = "Parking location updated successfully", data = result });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating parking location", error = ex.Message });
            }
        }

        /// <summary>
        /// DELETE /api/parkingowner/locations/{id}
        /// Delete parking location (only if no parking spaces exist)
        /// </summary>
        [HttpDelete("locations/{id}")]
        public async Task<IActionResult> DeleteParkingLocation(int id)
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var result = await _parkingOwnerService.DeleteLocationAsync(id, ownerId.Value);
                if (!result)
                {
                    return NotFound(new { message = "Parking location not found" });
                }

                return Ok(new { message = "Parking location deleted successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting parking location", error = ex.Message });
            }
        }

        /// <summary>
        /// PATCH /api/parkingowner/locations/{id}/status
        /// Toggle parking location status (active/inactive)
        /// </summary>
        [HttpPatch("locations/{id}/status")]
        public async Task<IActionResult> ToggleParkingLocationStatus(int id)
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var result = await _parkingOwnerService.ToggleLocationStatusAsync(id, ownerId.Value);
                if (result == null)
                {
                    return NotFound(new { message = "Parking location not found" });
                }

                return Ok(new { message = "Parking location status updated successfully", data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating parking location status", error = ex.Message });
            }
        }

        // =================== PARKING SPACES CRUD ===================

        /// <summary>
        /// GET /api/parkingowner/parking-spaces
        /// Get all parking spaces for the authenticated parking owner
        /// </summary>
        [HttpGet("parking-spaces")]
        public async Task<IActionResult> GetParkingSpaces()
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var spaces = await _parkingOwnerService.GetParkingSpacesByOwnerIdAsync(ownerId.Value);
                return Ok(new { data = spaces });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving parking spaces", error = ex.Message });
            }
        }

        /// <summary>
        /// GET /api/parkingowner/locations/{locationId}/parking-spaces
        /// Get all parking spaces for a specific location
        /// </summary>
        [HttpGet("locations/{locationId}/parking-spaces")]
        public async Task<IActionResult> GetParkingSpacesByLocation(int locationId)
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var spaces = await _parkingOwnerService.GetParkingSpacesByLocationIdAsync(locationId, ownerId.Value);
                return Ok(new { data = spaces });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving parking spaces for location", error = ex.Message });
            }
        }

        /// <summary>
        /// GET /api/parkingowner/parking-spaces/{id}
        /// Get a specific parking space by ID
        /// </summary>
        [HttpGet("parking-spaces/{id}")]
        public async Task<IActionResult> GetParkingSpace(int id)
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var space = await _parkingOwnerService.GetParkingSpaceByIdAsync(id, ownerId.Value);
                return Ok(new { data = space });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving parking space", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/parkingowner/parking-spaces
        /// Create a new parking space (requires existing location)
        /// </summary>
        [HttpPost("parking-spaces")]
        public async Task<IActionResult> CreateParkingSpace([FromBody] CreateParkingSpaceDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var createdSpace = await _parkingOwnerService.CreateParkingSpaceAsync(createDto, ownerId.Value);
                return CreatedAtAction(
                    nameof(GetParkingSpace),
                    new { id = createdSpace.Id },
                    new { message = "Parking space created successfully", data = createdSpace });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating parking space", error = ex.Message });
            }
        }

        /// <summary>
        /// PUT /api/parkingowner/parking-spaces/{id}
        /// Update parking space details
        /// </summary>
        [HttpPut("parking-spaces/{id}")]
        public async Task<IActionResult> UpdateParkingSpace(int id, [FromBody] UpdateParkingSpaceDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var result = await _parkingOwnerService.UpdateParkingSpaceAsync(id, updateDto, ownerId.Value);
                return Ok(new { message = "Parking space updated successfully", data = result });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating parking space", error = ex.Message });
            }
        }

        /// <summary>
        /// DELETE /api/parkingowner/parking-spaces/{id}
        /// Delete parking space (only if not occupied)
        /// </summary>
        [HttpDelete("parking-spaces/{id}")]
        public async Task<IActionResult> DeleteParkingSpace(int id)
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var result = await _parkingOwnerService.DeleteParkingSpaceAsync(id, ownerId.Value);
                if (!result)
                {
                    return NotFound(new { message = "Parking space not found" });
                }

                return Ok(new { message = "Parking space deleted successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting parking space", error = ex.Message });
            }
        }

        /// <summary>
        /// PATCH /api/parkingowner/parking-spaces/{id}/status
        /// Toggle parking space status (available/unavailable)
        /// </summary>
        [HttpPatch("parking-spaces/{id}/status")]
        public async Task<IActionResult> ToggleParkingSpaceStatus(int id)
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var result = await _parkingOwnerService.ToggleParkingSpaceStatusAsync(id, ownerId.Value);
                if (result == null)
                {
                    return NotFound(new { message = "Parking space not found" });
                }

                return Ok(new { message = "Parking space status updated successfully", data = result });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating parking space status", error = ex.Message });
            }
        }

        // =================== PROFILE MANAGEMENT ENDPOINTS ===================

        /// <summary>
        /// GET /api/parkingowner/profile
        /// Get current parking owner's profile information
        /// </summary>
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var profile = await _profileService.GetProfileAsync(ownerId.Value);
                return Ok(new { message = "Profile retrieved successfully", data = profile });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving profile", error = ex.Message });
            }
        }

        /// <summary>
        /// PUT /api/parkingowner/profile
        /// Update parking owner's profile information
        /// </summary>
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto updateProfileDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var updatedProfile = await _profileService.UpdateProfileAsync(ownerId.Value, updateProfileDto);
                return Ok(new { message = "Profile updated successfully", data = updatedProfile });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating profile", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/parkingowner/profile/picture
        /// Upload or update profile picture
        /// </summary>
        [HttpPost("profile/picture")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadProfilePicture([FromForm] ProfilePictureUploadDto dto)
        {
            try
            {
                if (dto.ProfilePicture == null || dto.ProfilePicture.Length == 0)
                {
                    return BadRequest(new { message = "Please select a profile picture to upload" });
                }

                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var profilePictureUrl = await _profileService.UpdateProfilePictureAsync(ownerId.Value, dto.ProfilePicture);
                return Ok(new
                {
                    message = "Profile picture uploaded successfully",
                    data = new { profilePictureUrl }
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error uploading profile picture", error = ex.Message });
            }
        }

        /// <summary>
        /// DELETE /api/parkingowner/profile/picture
        /// Remove profile picture
        /// </summary>
        [HttpDelete("profile/picture")]
        public async Task<IActionResult> RemoveProfilePicture()
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var removed = await _profileService.RemoveProfilePictureAsync(ownerId.Value);
                if (removed)
                {
                    return Ok(new { message = "Profile picture removed successfully" });
                }
                else
                {
                    return NotFound(new { message = "No profile picture found to remove" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error removing profile picture", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/parkingowner/profile/change-password
        /// Change password for parking owner
        /// </summary>
        [HttpPost("profile/change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var success = await _profileService.ChangePasswordAsync(ownerId.Value, changePasswordDto);
                if (success)
                {
                    return Ok(new { message = "Password changed successfully" });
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
                return StatusCode(500, new { message = "Error changing password", error = ex.Message });
            }
        }

        [HttpGet("bookings")]
        public async Task<IActionResult> GetBookings()
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var bookings = await _parkingOwnerService.GetBookingsByOwnerIdAsync(ownerId.Value);
                return Ok(new { data = bookings });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving bookings", error = ex.Message });
            }
        }

        /// <summary>
        /// GET /api/parkingowner/dashboard/stats
        /// Get dashboard statistics for the authenticated parking owner
        /// </summary>
        [HttpGet("dashboard/stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var stats = await _parkingOwnerService.GetDashboardStatsAsync(ownerId.Value);
                return Ok(new { data = stats });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving dashboard stats", error = ex.Message });
            }
        }

        /// <summary>
        /// GET /api/parkingowner/recent-bookings
        /// Get recent bookings for the authenticated parking owner
        /// </summary>
        [HttpGet("recent-bookings")]
        public async Task<IActionResult> GetRecentBookings()
        {
            try
            {
                var ownerId = GetParkingOwnerId();
                if (ownerId == null)
                {
                    return Unauthorized(new { message = "Invalid parking owner token" });
                }

                var bookings = await _parkingOwnerService.GetRecentBookingsAsync(ownerId.Value);
                return Ok(new { data = bookings });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving recent bookings", error = ex.Message });
            }
        }
    }
}