using System.ComponentModel.DataAnnotations;

namespace EducationalInnovations.Application.Models.Auths;

public class CreateUserDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string Password { get; set; }

}   