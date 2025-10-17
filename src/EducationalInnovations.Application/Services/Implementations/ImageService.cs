using EducationalInnovations.Domain.Exceptions;
using Microsoft.AspNetCore.Http;

namespace EducationalInnovations.Application.Services.Implementations;

public class ImageService : IImageService
{
    public async Task<string> UploadArticlePhotoAsync( IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ValidationException("Invalid image file.");

        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "photos");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);


        var fileName = $"{Path.GetRandomFileName()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/photos/{fileName}";
    }

    public Task<bool> DeleteArticlePhoto(string photo)
    {
        if (string.IsNullOrWhiteSpace(photo))
            throw new ValidationException("path is invalid.");

        var filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            photo.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)
        );

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            return Task.FromResult(true);
        }

        return Task.FromResult(false); // agar fayl topilmasa
    }
}