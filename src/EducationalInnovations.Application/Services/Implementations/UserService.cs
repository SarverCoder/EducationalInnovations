using AutoMapper;
using EducationalInnovations.Application.Helpers.PasswordHasher;
using EducationalInnovations.Application.Models;
using EducationalInnovations.Application.Models.Auths;
using EducationalInnovations.Application.Models.Users;
using EducationalInnovations.Domain.Entities;
using EducationalInnovations.Domain.Enums;
using EducationalInnovations.Domain.Exceptions;
using EducationalInnovations.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EducationalInnovations.Application.Services.Implementations;

public class UserService : IUserService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(DatabaseContext context, IMapper mapper, IPasswordHasher passwordHasher)
    {
        _context = context;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
    }

    public async Task<ApiResult<string>> CreateUserAsync(CreateUserDto dto)
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (existingUser is not null)
        {
            throw new ValidationException("User alrady exist");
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

        return ApiResult<string>.Success("User Successfully created");

    }

    public async Task<UserDto> GetUserByIdAsync(int id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);

        if (user is null)
        {
            throw new NotFoundException("User not found");
        }

        var userDto = _mapper.Map<UserDto>(user);

        return userDto;
    }

    public async Task<List<UserDto>> GetAllUsersAsync()
    {
        var users = await _context.Users.ToListAsync();

        return _mapper.Map<List<UserDto>>(users);
    }

    public async Task<ApiResult<string>> UpdateUserAsync(int id, UpdateUserDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);

        if (user is null)
        {
            throw new NotFoundException("User not found");
        }

        _mapper.Map(dto, user);

        await _context.SaveChangesAsync();
        return ApiResult<string>.Success("User successfully updated");

    }

    public async Task<ApiResult<string>> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);

        if (user is null)
        {
            throw new NotFoundException("User not found");
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return ApiResult<string>.Success("User successfully deleted");

    }
}