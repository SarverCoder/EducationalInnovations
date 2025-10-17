using EducationalInnovations.Domain.Common;

namespace EducationalInnovations.Domain.Entities;

public class ArticleTag : BaseClass
{
    public int ArticleId { get; set; }
    public int TagId { get; set; }

    // Navigation properties
    public virtual Article Article { get; set; }
    public virtual Tag Tag { get; set; }
}