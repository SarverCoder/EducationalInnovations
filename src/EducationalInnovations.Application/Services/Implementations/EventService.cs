using AutoMapper;
using EducationalInnovations.Application.Models;
using EducationalInnovations.Application.Models.Events;
using EducationalInnovations.Domain.Entities;
using EducationalInnovations.Domain.Exceptions;
using EducationalInnovations.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EducationalInnovations.Application.Services.Implementations;

public class EventService : IEventService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;

    public EventService(DatabaseContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ApiResult<string>> CreateEventAsync(CreateEventDto dto)
    {
        var eventModel = _mapper.Map<Event>(dto);

        await _context.Events.AddAsync(eventModel);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Event successfully created");

    }

    public async Task<EventDto> GetEventByIdAsync(int id)
    {
        var eventModel = await _context.Events.FirstOrDefaultAsync(x => x.Id == id);

        if (eventModel == null)
        {
            throw new NotFoundException("Event not found");
        }

        return _mapper.Map<EventDto>(eventModel);


    }

    public async Task<List<EventDto>> GetAllEventsAsync()
    {
        var events = await _context.Events.ToListAsync();

        return _mapper.Map<List<EventDto>>(events);
    }

    public async Task<List<EventDto>> GetEventByOrganaziedId(int userId)
    {
        var events = await _context.Events.Where(x => x.OrganizerId == userId).ToListAsync();

        return _mapper.Map<List<EventDto>>(events);

    }

    public async Task<ApiResult<string>> UpdateEventAsync(int id, UpdateEventDto dto)
    {
        var eventModel = await _context.Events.FirstOrDefaultAsync(x => x.Id == id);

        if (eventModel == null)
        {
            throw new NotFoundException("Event not found");
        }

        _mapper.Map(dto, eventModel);

        await _context.SaveChangesAsync();
        return ApiResult<string>.Success("Event successfully updated");
    }

    public async Task<ApiResult<string>> DeleteEventAsync(int id)
    {
        var eventModel = await _context.Events.FirstOrDefaultAsync(x => x.Id == id);

        if (eventModel == null)
        {
            throw new NotFoundException("Event not found");
        }

        _context.Events.Remove(eventModel);
        await _context.SaveChangesAsync();
        return ApiResult<string>.Success("Event successfully deleted");
    }
}