using EducationalInnovations.Application.Models.Auths;
using EducationalInnovations.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EducationalInnovations.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser(CreateUserDto dto)
    {
        return Ok(await _authService.RegisterUserTaskAsync(dto));
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginUser(LoginDto dto)
    {
        return Ok(await _authService.LoginAsync(dto));
    }
}
