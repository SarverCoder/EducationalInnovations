using EducationalInnovations.Application.Models;
using EducationalInnovations.Application.Models.Auths;
using EducationalInnovations.Application.Models.Users;

namespace EducationalInnovations.Application.Services;

public interface IUserService
{
    Task<ApiResult<string>> CreateUserAsync(CreateUserDto dto);
    Task<UserDto> GetUserByIdAsync(int id);
    Task<List<UserDto>> GetAllUsersAsync();
    Task<ApiResult<string>> UpdateUserAsync(int id, UpdateUserDto dto);
    Task<ApiResult<string>> DeleteUserAsync(int id);
}