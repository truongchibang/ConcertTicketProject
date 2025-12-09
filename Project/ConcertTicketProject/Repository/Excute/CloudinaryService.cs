using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using ConcertTicketProject.Services;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace ConcertTicketProject.Repository.Excute
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService(IConfiguration configuration)
        {
            var account = new Account(
                configuration["Cloudinary:CloudName"],
                configuration["Cloudinary:ApiKey"],
                configuration["Cloudinary:ApiSecret"]
            );
            _cloudinary = new Cloudinary(account);
        }

        public async Task<string> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, file.OpenReadStream()),
                Folder = "concert-images" 
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            return uploadResult.SecureUrl.AbsoluteUri;
        }

        public string GetImageUrl(string publicId)
        {
            if (string.IsNullOrEmpty(publicId)) return null;

            var transformation = new Transformation().Width(800).Height(600).Crop("fill");
            return _cloudinary.Api.UrlImgUp.Transform(transformation).BuildUrl(publicId);
        }
    }
}
