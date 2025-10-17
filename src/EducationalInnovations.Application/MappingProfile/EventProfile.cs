using AutoMapper;
using EducationalInnovations.Application.Models.Events;
using EducationalInnovations.Domain.Entities;

namespace EducationalInnovations.Application.MappingProfile;

public class EventProfile : Profile
{
    public EventProfile()
    {
        CreateMap<CreateEventDto, Event>();
        CreateMap<Event, EventDto>()
            .ForMember(dest => dest.Type, src => src.MapFrom(x => x.Type.ToString()));
        CreateMap<Event, UpdateEventDto>();
    }
}