using AutoMapper;
using EducationalInnovations.Application.Models.Auths;
using EducationalInnovations.Application.Models.Users;
using EducationalInnovations.Domain.Entities;

namespace EducationalInnovations.Application.MappingProfile;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<CreateUserDto, User>();
        CreateMap<User, UserDto>();
        CreateMap<User, UpdateUserDto>();
    }
}