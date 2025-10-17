using EducationalInnovations.Application.Helpers.GenerateJwt;
using EducationalInnovations.Application.Helpers.PasswordHasher;
using EducationalInnovations.Application.Models;
using EducationalInnovations.Application.Models.Auths;
using EducationalInnovations.Domain.Entities;
using EducationalInnovations.Domain.Enums;
using EducationalInnovations.Domain.Exceptions;
using EducationalInnovations.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EducationalInnovations.Application.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IJwtTokenHandler _jwtTokenHandler;
    private readonly IPasswordHasher _passwordHasher;
    private readonly DatabaseContext _context;

    public AuthService(IJwtTokenHandler jwtTokenHandler, IPasswordHasher passwordHasher, DatabaseContext context)
    {
        _jwtTokenHandler = jwtTokenHandler;
        _passwordHasher = passwordHasher;
        _context = context;
    }

    public async Task<ApiResult<string>> RegisterUserTaskAsync(CreateUserDto dto)
    {
        var existingEmail = await _context.Users.AnyAsync(x => x.Email == dto.Email);

        if (existingEmail)
        {
            throw new ValidationException("Email allaqachon mavjud");
        }

        var salt = Guid.NewGuid().ToString();
        var hash = _passwordHasher.Encrypt(dto.Password, salt);

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = UserRole.User,
            IsVerified = false
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("User royxatdan otdi. ");
    }

    public async Task<ApiResult<LoginResponseDto>> LoginAsync(LoginDto model)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == model.Email);

        if (user is null)
        {
            throw new NotFoundException("User not found");
        }

        if (!_passwordHasher.Verify(user.PasswordHash, model.Password, user.PasswordSalt))
        {
            throw new ValidationException("Login or Password wrong");
        }

        var accessToken = _jwtTokenHandler.GenerateAccessToken(user, Guid.NewGuid().ToString());
        var refreshToken = _jwtTokenHandler.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.TokenExpiryTime = DateTime.UtcNow.AddDays(7); // yoki siz belgilagan muddat
        await _context.SaveChangesAsync();

        return ApiResult<LoginResponseDto>.Success(new LoginResponseDto
        {
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role.ToString(),
            AccessToken = accessToken,
            RefreshToken = refreshToken
        });
    }
}