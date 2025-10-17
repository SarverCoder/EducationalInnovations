using EducationalInnovations.Application.Models;
using EducationalInnovations.Application.Models.Events;

namespace EducationalInnovations.Application.Services;

public interface IEventService
{
    Task<ApiResult<string>> CreateEventAsync(CreateEventDto dto);
    Task<EventDto> GetEventByIdAsync(int id);
    Task<List<EventDto>> GetAllEventsAsync();
    Task<List<EventDto>> GetEventByOrganaziedId(int userId);
    Task<ApiResult<string>> UpdateEventAsync(int id, UpdateEventDto dto);
    Task<ApiResult<string>> DeleteEventAsync(int id);
}