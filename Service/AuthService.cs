// Service/AuthService.cs
using Microsoft.EntityFrameworkCore;
using ParkingLocator.DTOs;
using ParkingLocator.Model;
using ParkingLocator.Service.IService;
using ParkingLocator.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ParkingLocator.Service
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;
        private readonly ITokenService _tokenService;

        public AuthService(
            AppDbContext context,
            IConfiguration configuration,
            ILogger<AuthService> logger,
             ITokenService tokenService)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
            _tokenService = tokenService;
        }

        public async Task<LoginResponseDto> RegisterAsync(UnifiedRegistrationDto registrationDto)
        {
            // Check if email already exists
            if (await EmailExistsAsync(registrationDto.Email))
            {
                throw new InvalidOperationException("Email is already registered");
            }

            // Create user entity
            var user = new User
            {
                FirstName = registrationDto.FirstName,
                LastName = registrationDto.LastName,
                Email = registrationDto.Email.ToLower(),
                Phone = registrationDto.Phone,
                Password = registrationDto.Password, // Store password as plain text
                Role = registrationDto.Role.ToLower(),
                City = registrationDto.City,
                Address = registrationDto.Address,
                AcceptTerms = registrationDto.AcceptTerms,
                AcceptPrivacy = registrationDto.AcceptPrivacy,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Set role-specific fields for parking owners
            if (registrationDto.Role.Equals(UserRoles.ParkingOwner, StringComparison.OrdinalIgnoreCase))
            {
                user.BusinessName = registrationDto.BusinessName;
                user.BusinessType = registrationDto.BusinessType;
                user.BusinessAddress = registrationDto.BusinessAddress;
                user.BusinessDescription = registrationDto.BusinessDescription;
                user.TotalSlots = registrationDto.TotalSlots;
                user.HourlyRate = registrationDto.HourlyRate;
                user.DailyRate = registrationDto.DailyRate;
            }

            // Save to database
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("User registered successfully with email: {Email} and role: {Role}",
                registrationDto.Email, registrationDto.Role);

            // Create response
            var userResponse = MapToUserResponseDto(user);
            var token = _tokenService.GenerateJwtToken(userResponse);

            return new LoginResponseDto
            {
                User = userResponse,
                Token = token,
                RefreshToken = $"refresh-token-{DateTime.Now.Ticks}"
            };
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == loginDto.Email.ToLower());

            if (user == null || user.Password != loginDto.Password) // Simple password comparison
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException("Account is deactivated. Please contact support.");
            }

            _logger.LogInformation("User logged in successfully: {Email}", loginDto.Email);

            // Create response
            var userResponse = MapToUserResponseDto(user);
            var token = _tokenService.GenerateJwtToken(userResponse);

            return new LoginResponseDto
            {
                User = userResponse,
                Token = token,
                RefreshToken = $"refresh-token-{DateTime.Now.Ticks}"
            };
        }

        public async Task<object> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == forgotPasswordDto.Email.ToLower());

            if (user == null)
            {
                // Don't reveal if email exists for security reasons
                return new { message = "If an account with that email exists, a password reset link has been sent." };
            }

            // Generate password reset token (in a real app, you'd send an email)
            var resetToken = GeneratePasswordResetToken();

            _logger.LogInformation("Password reset requested for email: {Email}", forgotPasswordDto.Email);

            // In a real application, you would:
            // 1. Save the reset token to database with expiration
            // 2. Send email with reset link
            // 3. Provide endpoint to reset password with token

            return new
            {
                message = "If an account with that email exists, a password reset link has been sent.",
                // For development/testing purposes only - remove in production
                resetToken = resetToken
            };
        }

        public async Task<UserResponseDto?> ValidateUserAsync(string email, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

            if (user == null || user.Password != password || !user.IsActive) // Simple password comparison
            {
                return null;
            }

            return MapToUserResponseDto(user);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email.ToLower() == email.ToLower());
        }

        private static UserResponseDto MapToUserResponseDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                City = user.City,
                Address = user.Address,
                BusinessName = user.BusinessName,
                BusinessType = user.BusinessType,
                BusinessAddress = user.BusinessAddress,
                BusinessDescription = user.BusinessDescription,
                TotalSlots = user.TotalSlots,
                HourlyRate = user.HourlyRate,
                DailyRate = user.DailyRate,
                CreatedAt = user.CreatedAt
            };
        }

        private static string GeneratePasswordResetToken()
        {
            return $"reset-token-{DateTime.Now.Ticks}";
        }
    }
}