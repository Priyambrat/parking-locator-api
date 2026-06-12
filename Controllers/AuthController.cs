// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using ParkingLocator.DTOs;
using ParkingLocator.Service.IService;
using ParkingLocator.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ParkingLocator.Model;

namespace ParkingLocator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Universal registration endpoint for all user types
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UnifiedRegistrationDto registrationDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validate role
                if (!UserRoles.IsValidRole(registrationDto.Role))
                {
                    return BadRequest(new { message = $"Invalid role. Valid roles are: {string.Join(", ", UserRoles.AllRoles)}" });
                }

                // Additional validation for parking owner
                if (registrationDto.Role.Equals(UserRoles.ParkingOwner, StringComparison.OrdinalIgnoreCase))
                {
                    var parkingOwnerValidation = ValidateParkingOwnerFields(registrationDto);
                    if (parkingOwnerValidation != null)
                    {
                        return BadRequest(parkingOwnerValidation);
                    }
                }

                var result = await _authService.RegisterAsync(registrationDto);

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during registration" });
            }
        }

        /// <summary>
        /// Universal login endpoint for all user types
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _authService.LoginAsync(loginDto);

                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during login" });
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _authService.ForgotPasswordAsync(forgotPasswordDto);

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }

        /// <summary>
        /// Get demo data for parking owner registration
        /// </summary>
        [HttpGet("demo-data/parking-owner")]
        public IActionResult GetParkingOwnerDemoData()
        {
            var demoData = new UnifiedRegistrationDto
            {
                FirstName = "John",
                LastName = "Parking",
                Email = "john.parking@example.com",
                Phone = "+1 (555) 123-4567",
                Password = "password123",
                ConfirmPassword = "password123",
                Role = UserRoles.ParkingOwner,
                BusinessName = "Downtown Parking Solutions",
                BusinessType = "company",
                BusinessAddress = "123 Main Street, Downtown, City, State 12345",
                BusinessDescription = "Premium parking facility located in the heart of downtown. We offer secure, well-lit parking spaces with 24/7 access and CCTV surveillance.",
                TotalSlots = 50,
                HourlyRate = 5,
                DailyRate = 25,
                AcceptTerms = true,
                AcceptPrivacy = true
            };

            return Ok(demoData);
        }

        /// <summary>
        /// Get demo data for user registration
        /// </summary>
        [HttpGet("demo-data/user")]
        public IActionResult GetUserDemoData()
        {
            var demoData = new UnifiedRegistrationDto
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Phone = "+1 (555) 123-4567",
                Password = "password123",
                ConfirmPassword = "password123",
                Role = UserRoles.User,
                City = "new-york",
                Address = "123 Main Street, New York, NY 10001",
                AcceptTerms = true,
                AcceptPrivacy = true
            };

            return Ok(demoData);
        }

        /// <summary>
        /// Get demo data for admin registration
        /// </summary>
        [HttpGet("demo-data/admin")]
        public IActionResult GetAdminDemoData()
        {
            var demoData = new UnifiedRegistrationDto
            {
                FirstName = "Admin",
                LastName = "User",
                Email = "admin@parkinglocator.com",
                Phone = "+1 (555) 999-0000",
                Password = "admin123",
                ConfirmPassword = "admin123",
                Role = UserRoles.Admin,
                AcceptTerms = true,
                AcceptPrivacy = true
            };

            return Ok(demoData);
        }

        private object? ValidateParkingOwnerFields(UnifiedRegistrationDto dto)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.BusinessName))
                errors.Add("Business name is required for parking owners");

            if (string.IsNullOrWhiteSpace(dto.BusinessType))
                errors.Add("Business type is required for parking owners");

            if (string.IsNullOrWhiteSpace(dto.BusinessAddress))
                errors.Add("Business address is required for parking owners");

            if (string.IsNullOrWhiteSpace(dto.BusinessDescription))
                errors.Add("Business description is required for parking owners");

            if (!dto.TotalSlots.HasValue || dto.TotalSlots <= 0)
                errors.Add("Total slots must be greater than 0 for parking owners");

            if (!dto.HourlyRate.HasValue || dto.HourlyRate <= 0)
                errors.Add("Hourly rate must be greater than 0 for parking owners");

            if (!dto.DailyRate.HasValue || dto.DailyRate <= 0)
                errors.Add("Daily rate must be greater than 0 for parking owners");

            return errors.Any() ? new { message = "Validation failed", errors } : null;
        }
    }
}