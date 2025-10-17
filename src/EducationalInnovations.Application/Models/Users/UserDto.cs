using EducationalInnovations.Domain.Enums;

namespace EducationalInnovations.Application.Models.Users;

public class UserDto
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string? PhoneNumber { get; set; }
    public UserRole Role { get; set; }
    public bool IsVerified { get; set; }
}