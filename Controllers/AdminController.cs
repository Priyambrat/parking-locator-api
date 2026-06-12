// Controllers/AdminController.cs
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
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly IProfileService _profileService;

        public AdminController(IAdminService adminService, IProfileService profileService)
        {
            _adminService = adminService;
            _profileService = profileService;
        }

        private int? GetAdminId()
        {
            // Check if user is authenticated
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return null;
            }

            // Check if user has parking owner role (case-insensitive)
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(userRole) ||
                !userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            // Get parking owner ID from claims
            var userIdClaim = User.FindFirst("AdminId")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int adminId))
            {
                return adminId;
            }
            return null;
        }


        /// <summary>
        /// GET /api/admin/parking-owners
        /// Get all parking owners for the component
        /// </summary>
        [HttpGet("parking-owners")]
        public async Task<IActionResult> GetAllParkingOwners()
        {
            try
            {
                var parkingOwners = await _adminService.GetAllParkingOwnersAsync();
                return Ok(new { data = parkingOwners });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving parking owners", error = ex.Message });
            }
        }

        /// <summary>
        /// PUT /api/admin/parking-owners/{id}
        /// Update parking owner details
        /// </summary>
        [HttpPut("parking-owners/{id}")]
        public async Task<IActionResult> UpdateParkingOwner(int id, [FromBody] UpdateParkingOwnerDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _adminService.UpdateParkingOwnerAsync(id, updateDto);
                if (result == null)
                {
                    return NotFound(new { message = "Parking owner not found" });
                }

                return Ok(new { message = "Parking owner updated successfully", data = result });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating parking owner", error = ex.Message });
            }
        }

        /// <summary>
        /// DELETE /api/admin/parking-owners/{id}
        /// Delete parking owner
        /// </summary>
        [HttpDelete("parking-owners/{id}")]
        public async Task<IActionResult> DeleteParkingOwner(int id)
        {
            try
            {
                var result = await _adminService.DeleteParkingOwnerAsync(id);
                if (!result)
                {
                    return NotFound(new { message = "Parking owner not found" });
                }

                return Ok(new { message = "Parking owner deleted successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting parking owner", error = ex.Message });
            }
        }

        /// <summary>
        /// PATCH /api/admin/parking-owners/{id}/status
        /// Update parking owner status (active/inactive)
        /// </summary>
        [HttpPatch("parking-owners/{id}/status")]
        public async Task<IActionResult> UpdateParkingOwnerStatus(int id, [FromBody] UpdateStatusDto statusDto)
        {
            try
            {
                var result = await _adminService.UpdateParkingOwnerStatusAsync(id, statusDto.Status);
                if (result == null)
                {
                    return NotFound(new { message = "Parking owner not found" });
                }

                return Ok(new { message = "Status updated successfully", data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating status", error = ex.Message });
            }
        }

        // =================== USERS MANAGEMENT ===================

        /// <summary>
        /// GET /api/admin/users
        /// </summary>
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _adminService.GetAllUsersAsync();
                return Ok(new { data = users });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving users", error = ex.Message });
            }
        }

        /// <summary>
        /// PUT /api/admin/users/{id}
        /// </summary>
        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _adminService.UpdateUserAsync(id, updateDto);
                if (result == null)
                {
                    return NotFound(new { message = "User not found" });
                }

                return Ok(new { message = "User updated successfully", data = result });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating user", error = ex.Message });
            }
        }

        /// <summary>
        /// DELETE /api/admin/users/{id}
        /// </summary>
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var result = await _adminService.DeleteUserAsync(id);
                if (!result)
                {
                    return NotFound(new { message = "User not found" });
                }

                return Ok(new { message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting user", error = ex.Message });
            }
        }

        /// <summary>
        /// PATCH /api/admin/users/{id}/status
        /// </summary>
        [HttpPatch("users/{id}/status")]
        public async Task<IActionResult> UpdateUserStatus(int id, [FromBody] UpdateStatusDto statusDto)
        {
            try
            {
                var result = await _adminService.UpdateUserStatusAsync(id, statusDto.Status);
                if (result == null)
                {
                    return NotFound(new { message = "User not found" });
                }

                return Ok(new { message = "Status updated successfully", data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating status", error = ex.Message });
            }
        }

        // =================== ADMIN PROFILE MANAGEMENT ENDPOINTS ===================

        /// <summary>
        /// GET /api/admin/profile
        /// Get current admin's profile information
        /// </summary>
        [HttpGet("profile")]
        public async Task<IActionResult> GetAdminProfile()
        {
            try
            {
                var adminId = GetAdminId();
                if (adminId == null)
                {
                    return Unauthorized(new { message = "Invalid admin token" });
                }

                var profile = await _profileService.GetAdminProfileAsync(adminId.Value);
                return Ok(new { message = "Admin profile retrieved successfully", data = profile });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving admin profile", error = ex.Message });
            }
        }

        /// <summary>
        /// PUT /api/admin/profile
        /// Update admin's profile information
        /// </summary>
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateAdminProfile([FromBody] UpdateAdminProfileDto updateProfileDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var adminId = GetAdminId();
                if (adminId == null)
                {
                    return Unauthorized(new { message = "Invalid admin token" });
                }

                var updatedProfile = await _profileService.UpdateAdminProfileAsync(adminId.Value, updateProfileDto);
                return Ok(new { message = "Admin profile updated successfully", data = updatedProfile });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating admin profile", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/admin/profile/picture
        /// Upload or update admin profile picture
        /// </summary>
        [HttpPost("profile/picture")]
        public async Task<IActionResult> UploadAdminProfilePicture([FromForm] AdminProfilePictureUploadDto dto)
        {
            try
            {
                if (dto.ProfilePicture == null || dto.ProfilePicture.Length == 0)
                {
                    return BadRequest(new { message = "Please select a profile picture to upload" });
                }

                var adminId = GetAdminId();
                if (adminId == null)
                {
                    return Unauthorized(new { message = "Invalid admin token" });
                }

                var profilePictureUrl = await _profileService.UpdateAdminProfilePictureAsync(adminId.Value, dto.ProfilePicture);
                return Ok(new
                {
                    message = "Admin profile picture uploaded successfully",
                    data = new { profilePictureUrl = profilePictureUrl }
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error uploading admin profile picture", error = ex.Message });
            }
        }

        /// <summary>
        /// DELETE /api/admin/profile/picture
        /// Remove admin profile picture
        /// </summary>
        [HttpDelete("profile/picture")]
        public async Task<IActionResult> RemoveAdminProfilePicture()
        {
            try
            {
                var adminId = GetAdminId();
                if (adminId == null)
                {
                    return Unauthorized(new { message = "Invalid admin token" });
                }

                var removed = await _profileService.RemoveAdminProfilePictureAsync(adminId.Value);
                if (removed)
                {
                    return Ok(new { message = "Admin profile picture removed successfully" });
                }
                else
                {
                    return NotFound(new { message = "No profile picture found to remove" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error removing admin profile picture", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/admin/profile/change-password
        /// Change password for admin
        /// </summary>
        [HttpPost("profile/change-password")]
        public async Task<IActionResult> ChangeAdminPassword([FromBody] AdminChangePasswordDto changePasswordDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var adminId = GetAdminId();
                if (adminId == null)
                {
                    return Unauthorized(new { message = "Invalid admin token" });
                }

                var success = await _profileService.ChangeAdminPasswordAsync(adminId.Value, changePasswordDto);
                if (success)
                {
                    return Ok(new { message = "Admin password changed successfully" });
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
                return StatusCode(500, new { message = "Error changing admin password", error = ex.Message });
            }
        }

        // =================== ADD THESE METHODS TO AdminController.cs ===================

        /// <summary>
        /// GET /api/admin/dashboard/total-bookings
        /// Get total bookings count
        /// </summary>
        [HttpGet("dashboard/total-bookings")]
        public async Task<IActionResult> GetTotalBookings()
        {
            try
            {
                var totalBookings = await _adminService.GetTotalBookingsAsync();
                return Ok(new { data = totalBookings });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving total bookings", error = ex.Message });
            }
        }

        /// <summary>
        /// GET /api/admin/dashboard/total-revenue
        /// Get total revenue from all bookings
        /// </summary>
        [HttpGet("dashboard/total-revenue")]
        public async Task<IActionResult> GetTotalRevenue()
        {
            try
            {
                var totalRevenue = await _adminService.GetTotalRevenueAsync();
                return Ok(new { data = totalRevenue });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving total revenue", error = ex.Message });
            }
        }

        [HttpGet("dashboard/user-registration-chart")]
        public async Task<IActionResult> GetUserRegistrationChart([FromQuery] int months = 6)
        {
            try
            {
                var chartData = await _adminService.GetUserRegistrationChartAsync(months);
                return Ok(new { data = chartData });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving user registration chart data", error = ex.Message });
            }
        }

        [HttpGet("dashboard/revenue-chart")]
        public async Task<IActionResult> GetRevenueChart([FromQuery] int months = 6)
        {
            try
            {
                var chartData = await _adminService.GetRevenueChartAsync(months);
                return Ok(new { data = chartData });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving revenue chart data", error = ex.Message });
            }
        }

        [HttpGet("dashboard/booking-status-chart")]
        public async Task<IActionResult> GetBookingStatusChart()
        {
            try
            {
                var chartData = await _adminService.GetBookingStatusChartAsync();
                return Ok(new { data = chartData });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving booking status chart data", error = ex.Message });
            }
        }

        [HttpGet("dashboard/parking-utilization-chart")]
        public async Task<IActionResult> GetParkingUtilizationChart()
        {
            try
            {
                var chartData = await _adminService.GetParkingUtilizationChartAsync();
                return Ok(new { data = chartData });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving parking utilization chart data", error = ex.Message });
            }
        }


    }
}