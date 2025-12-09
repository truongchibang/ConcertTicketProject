namespace ConcertTicketProject.Services
{
    public interface ICloudinaryService
    {
        Task<string> UploadImageAsync(IFormFile file);
        string GetImageUrl(string publicId);
    }
}
