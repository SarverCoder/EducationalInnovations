using AutoMapper;
using EducationalInnovations.Application.Models.Tags;
using EducationalInnovations.Domain.Entities;

namespace EducationalInnovations.Application.MappingProfile;

public class TagProfile : Profile   
{
    public TagProfile()
    {
        CreateMap<CreateTagDto, Tag>();
        CreateMap<UpdateTagDto, Tag>();
        CreateMap<Tag, TagDto>();
    }
}