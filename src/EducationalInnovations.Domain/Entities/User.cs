using EducationalInnovations.Domain.Common;
using EducationalInnovations.Domain.Enums;

namespace EducationalInnovations.Domain.Entities;

public class User : BaseClass
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string PasswordHash { get; set; }
    public string PasswordSalt { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? TokenExpiryTime { get; set; }
    public UserRole Role { get; set; }
    public bool IsVerified { get; set; }

    // Navigation properties
    public virtual ICollection<Article> Articles { get; set; } = new List<Article>();

}
