using Microsoft.IdentityModel.Tokens;
using ParkingLocator.DTOs;
using ParkingLocator.Service.IService;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ParkingLocator.Service
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateJwtToken(UserResponseDto user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];
            var expirationMinutes = int.Parse(jwtSettings["ExpirationInMinutes"]);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var issuedAt = DateTime.UtcNow;
            var expiresAt = issuedAt.AddMinutes(expirationMinutes);
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),              // 🔥 Add sub explicitly
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),                // Still required for .NET logic
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                //new Claim(JwtRegisteredClaimNames.Iat, now.ToString(), ClaimValueTypes.Integer64),
                //new Claim(JwtRegisteredClaimNames.Nbf, now.ToString(), ClaimValueTypes.Integer64)
            };

            // Role-specific claim
            switch (user.Role?.ToLower())
            {
                case "parkingowner":
                    claims.Add(new Claim("ParkingOwnerId", user.Id.ToString()));
                    break;
                case "admin":
                    claims.Add(new Claim("AdminId", user.Id.ToString()));
                    break;
                case "user":
                    claims.Add(new Claim("UserId", user.Id.ToString()));
                    break;
            }

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: issuedAt,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
