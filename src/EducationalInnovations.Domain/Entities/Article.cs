using EducationalInnovations.Domain.Common;
using EducationalInnovations.Domain.Enums;

namespace EducationalInnovations.Domain.Entities;

public class Article : Auditable
{
    public string Title { get; set; }
    public string Summary { get; set; }
    public string Content { get; set; }
    public string? ImageUrl { get; set; }
    public int AuthorId { get; set; }
    public ArticleCategory Category { get; set; } 
    public ArticleStatus Status { get; set; } 
    public DateTime? PublishedAt { get; set; }
    public int ViewCount { get; set; }
    public int LikeCount { get; set; }

    // Navigation properties
    public virtual User Author { get; set; }
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public virtual ICollection<ArticleTag> ArticleTags { get; set; } = new List<ArticleTag>();
}