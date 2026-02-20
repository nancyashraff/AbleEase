using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
   public interface IImageService
    {


        Task DeleteAsync(string? imageUrl);
        Task<string?> UploadAsync(IFormFile file);

    }
}
