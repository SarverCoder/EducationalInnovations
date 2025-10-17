using EducationalInnovations.Application.Models.Events;
using EducationalInnovations.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EducationalInnovations.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EventController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateEvent(CreateEventDto dto)
    {
        return Ok(await _eventService.CreateEventAsync(dto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEventById(int id)
    {
        return Ok(await _eventService.GetEventByIdAsync(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetAllEvents()
    {
        return Ok(await _eventService.GetAllEventsAsync());
    }

    [HttpGet("user/{id}")]
    public async Task<IActionResult> GetEventsByUserId(int id)
    {
        return Ok(await _eventService.GetEventByOrganaziedId(id));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEvent(int id, UpdateEventDto dto)
    {
        return Ok(await _eventService.UpdateEventAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        return Ok(await _eventService.DeleteEventAsync(id));
    }


}
