using EducationalInnovations.Domain.Common;

namespace EducationalInnovations.Domain.Entities;

public class Tag : BaseClass
{
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation properties
    public virtual ICollection<ArticleTag> ArticleTags { get; set; } = new List<ArticleTag>();
}