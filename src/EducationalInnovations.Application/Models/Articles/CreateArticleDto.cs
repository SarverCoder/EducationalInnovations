using EducationalInnovations.Domain.Enums;

namespace EducationalInnovations.Application.Models.Articles;

public class CreateArticleDto
{
    public string Title { get; set; }
    public string Summary { get; set; }
    public string Content { get; set; }
    public int AuthorId { get; set; }
    public ArticleCategory Category { get; set; }

    public List<int> TagIds { get; set; } = new();
}