using AutoMapper;
using EducationalInnovations.Application.Models.Articles;
using EducationalInnovations.Domain.Entities;

namespace EducationalInnovations.Application.MappingProfile;

public class ArticleProfile : Profile
{
    public ArticleProfile()
    {
        CreateMap<CreateArticleDto, Article>();
        CreateMap<Article, ArticleDto>()
            .ForMember(dest => dest.AuthorName,
                opt => opt.MapFrom(src => src.Author.FirstName + " " + src.Author.LastName))
            .ForMember(dest => dest.Tags,
                opt => opt.MapFrom(src => src.ArticleTags.Select(at => at.Tag.Name)))
            .ForMember(dest => dest.Category,
                opt => opt.MapFrom(src => src.Category.ToString()))
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.Status.ToString()));
    }
}