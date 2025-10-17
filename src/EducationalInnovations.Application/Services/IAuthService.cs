using EducationalInnovations.Application.Models;
using EducationalInnovations.Application.Models.Auths;

namespace EducationalInnovations.Application.Services;

public interface IAuthService
{
    Task<ApiResult<string>> RegisterUserTaskAsync(CreateUserDto dto);
    Task<ApiResult<LoginResponseDto>> LoginAsync(LoginDto model);
}