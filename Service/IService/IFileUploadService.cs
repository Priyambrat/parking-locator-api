namespace ParkingLocator.Service.IService
{
    public interface IFileUploadService
    {
        Task<string> UploadProfilePictureAsync(IFormFile file, int userId);
        Task<bool> DeleteProfilePictureAsync(string fileName);
        bool IsValidImageFile(IFormFile file);
    }
}
