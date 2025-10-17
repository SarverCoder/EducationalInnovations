namespace EducationalInnovations.Application.Models.Articles;

public class ArticleDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Summary { get; set; }
    public string Content { get; set; }
    public string? ImageUrl { get; set; }
    public string AuthorName { get; set; }
    public string Category { get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public int ViewCount { get; set; }
    public int LikeCount { get; set; }

    // Tags
    public List<string> Tags { get; set; } = new();
}