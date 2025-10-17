using EducationalInnovations.Application.Models.Articles;
using EducationalInnovations.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EducationalInnovations.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ArticleController : ControllerBase
{
    private readonly IArticleService _articleService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public ArticleController(IArticleService articleService, IHttpContextAccessor httpContextAccessor)
    {
        _articleService = articleService;
        _httpContextAccessor = httpContextAccessor;
    }

    private string GetBaseUrl()
    {
        var request = _httpContextAccessor.HttpContext?.Request;
        if (request == null)
            return string.Empty;

        return $"{request.Scheme}://{request.Host}";
    }

    private void SetImagesBaseUrl(ArticleDto dto)
    {
        if (dto?.ImageUrl == null)
            return;

        var baseUrl = GetBaseUrl();
        
        dto.ImageUrl = $"{baseUrl}{dto.ImageUrl}";
        
    }

    private void SetImagesBaseUrl(IEnumerable<ArticleDto> products)
    {
        if (products == null)
            return;

        foreach (var product in products)
            SetImagesBaseUrl(product);
    }



    [HttpPost]
    public async Task<IActionResult> CreateArticle(CreateArticleDto dto)
    {
        return Ok(await _articleService.CreateArticleAsync(dto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetArticleById(int id)
    {
        var article = await _articleService.GetArticleByIdAsync(id);
        SetImagesBaseUrl(article);
        return Ok(article);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllArticles()
    {
        var articles = await _articleService.GetAllArticles();
        SetImagesBaseUrl(articles);
        return Ok(articles);
    }

    [HttpGet("publish")]
    public async Task<IActionResult> GetAllPublishArticle()
    {
        var articles = await _articleService.GetPublishedAsync();
        SetImagesBaseUrl(articles);
        return Ok(articles);
    }
        
    [HttpGet("author/{authorId}")]  
    public async Task<IActionResult> GetAllArticlesByAuthorId(int authorId)
    {
        var articles = await _articleService.GetArticleByAuthorAsync(authorId);
        SetImagesBaseUrl(articles);
        return Ok(articles); 
    }

    [HttpPost("image-upload")]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        return Ok(await _articleService.UploadImageArticleAsync(id, file));
    }

    [HttpPost("publish/{id}")]
    public async Task<IActionResult> PublishArticle(int id)
    {
        return Ok(await _articleService.PublishAsync(id));
    }

}
