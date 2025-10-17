using EducationalInnovations.Domain.Common;

namespace EducationalInnovations.Domain.Entities;

public class Comment : Auditable
{
    public string Content { get; set; }
    public int ArticleId { get; set; }
    public int UserId { get; set; }
    public int? ParentCommentId { get; set; }
    public bool IsApproved { get; set; }

    // Navigation properties
    public virtual Article Article { get; set; }
    public virtual User User { get; set; }
    public virtual Comment ParentComment { get; set; }
    public virtual ICollection<Comment> Replies { get; set; } = new List<Comment>();
}