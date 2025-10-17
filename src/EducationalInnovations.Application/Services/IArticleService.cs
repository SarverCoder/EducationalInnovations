using EducationalInnovations.Application.Models;
using EducationalInnovations.Application.Models.Articles;
using Microsoft.AspNetCore.Http;

namespace EducationalInnovations.Application.Services;

public interface IArticleService
{
    Task<ApiResult<string>> CreateArticleAsync(CreateArticleDto dto);
    Task<ArticleDto> GetArticleByIdAsync(int id);
    Task<List<ArticleDto>> GetAllArticles();
    Task<List<ArticleDto>> GetPublishedAsync();
    Task<List<ArticleDto>> GetArticleByAuthorAsync(int authorId);
    Task<ApiResult<string>> UploadImageArticleAsync(int id, IFormFile file);
    Task<ApiResult<string>> PublishAsync(int id);

}                   