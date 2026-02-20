using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AbleEaseCore.IServices;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace AbleEaseCore.Services
{
 

    public class ImageService : IImageService
    {
        private readonly Cloudinary _cloudinary;

        public ImageService(IConfiguration config)
        {
            var acc = new Account(
                config["Cloudinary:CloudName"],
                config["Cloudinary:ApiKey"],
                config["Cloudinary:ApiSecret"]
            );

            _cloudinary = new Cloudinary(acc);
        }

        public async Task<string?> UploadAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            using var stream = file.OpenReadStream();

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = "ableease"
            };

            var result = await _cloudinary.UploadAsync(uploadParams);

            if (result?.SecureUrl == null)
            {
                Console.WriteLine($"Upload failed. Error: {result?.Error?.Message}");
                return null;
            }

            Console.WriteLine($"Upload successful. Image URL: {result.SecureUrl}");
            return result.SecureUrl?.ToString();
        }


        public async Task DeleteAsync(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;

            
            var uri = new Uri(imageUrl);
            var segments = uri.Segments;
            var fileName = segments.Last(); // programA.jpg
            var publicId = $"ableease/{Path.GetFileNameWithoutExtension(fileName)}";

            var deletionParams = new DeletionParams(publicId);
            await _cloudinary.DestroyAsync(deletionParams);
        }

    }

}
