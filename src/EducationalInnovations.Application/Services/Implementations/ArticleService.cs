using AutoMapper;
using EducationalInnovations.Application.Models;
using EducationalInnovations.Application.Models.Articles;
using EducationalInnovations.Domain.Entities;
using EducationalInnovations.Domain.Enums;
using EducationalInnovations.Domain.Exceptions;
using EducationalInnovations.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace EducationalInnovations.Application.Services.Implementations;

public class ArticleService : IArticleService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    private readonly IImageService _imageService;

    public ArticleService(DatabaseContext context, IMapper mapper, IImageService imageService)
    {
        _context = context;
        _mapper = mapper;
        _imageService = imageService;
    }

    public async Task<ApiResult<string>> CreateArticleAsync(CreateArticleDto dto)
    {

        var article = new Article
        {
            Title = dto.Title,
            Summary = dto.Summary,
            Content = dto.Content,
            AuthorId = dto.AuthorId,
            Category = dto.Category,
            Status = ArticleStatus.Draft,
        };

        // Taglarni qo‘shish
        foreach (var tagId in dto.TagIds.Distinct())
        {
            article.ArticleTags.Add(new ArticleTag
            {
                TagId = tagId,
                Article = article
            });
        }

        await _context.Articles.AddAsync(article);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Article successfully created");
    }

    public async Task<ArticleDto> GetArticleByIdAsync(int id)
    {
        var article = await _context.Articles
            .Include(a => a.Author)
            .Include(a => a.ArticleTags).ThenInclude(at => at.Tag)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (article == null)
            throw new NotFoundException("Article not found");

        return _mapper.Map<ArticleDto>(article);
    }

    public async Task<List<ArticleDto>> GetAllArticles()
    {
        var articles = await _context.Articles
            .Include(a => a.Author)
            .Include(a => a.ArticleTags).ThenInclude(at => at.Tag)
            .ToListAsync();

        return _mapper.Map<List<ArticleDto>>(articles);
    }

    public async Task<List<ArticleDto>> GetPublishedAsync()
    {
        var articles = await _context.Articles
            .Include(a => a.Author)
            .Include(a => a.ArticleTags)
            .ThenInclude(at => at.Tag)
            .Where(a => a.Status == ArticleStatus.Published)
            .ToListAsync();

        return _mapper.Map<List<ArticleDto>>(articles);
    }

    public async Task<List<ArticleDto>> GetArticleByAuthorAsync(int authorId)
    {
        var articles = await _context.Articles
            .Include(a => a.Author)
            .Include(a => a.ArticleTags)
            .ThenInclude(at => at.Tag)
            .Where(a => a.AuthorId == authorId)
            .ToListAsync();

        return _mapper.Map<List<ArticleDto>>(articles);
    }

    public async Task<ApiResult<string>> UploadImageArticleAsync(int id, IFormFile file)
    {
        var admin = await _context.Articles.FirstOrDefaultAsync(x => x.Id == id);

        if (admin is null)
        {
            throw new NotFoundException("Admin not found");
        }

        var res = admin.ImageUrl != null && await _imageService.DeleteArticlePhoto(admin.ImageUrl);

        admin.ImageUrl = await _imageService.UploadArticlePhotoAsync(file);

        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Photo successfully uploaded");
    }

    public async Task<ApiResult<string>> PublishAsync(int id)
    {
        var article = await _context.Articles.FirstOrDefaultAsync(x => x.Id == id);

        if (article is null)
        {
            throw new NotFoundException("Article not found");
        }

        article.Status = ArticleStatus.Published;
        article.PublishedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Article successfully published");
    }

   
}