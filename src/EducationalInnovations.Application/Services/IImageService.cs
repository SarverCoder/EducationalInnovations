using Microsoft.AspNetCore.Http;

namespace EducationalInnovations.Application.Services;

public interface IImageService
{
    Task<string> UploadArticlePhotoAsync(IFormFile file);
    Task<bool> DeleteArticlePhoto(string photo);    
}