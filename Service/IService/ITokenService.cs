using ParkingLocator.DTOs;

namespace ParkingLocator.Service.IService
{
    public interface ITokenService
    {
        string GenerateJwtToken(UserResponseDto user);
    }
}
