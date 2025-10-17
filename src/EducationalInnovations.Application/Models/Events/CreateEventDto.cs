using EducationalInnovations.Domain.Enums;

namespace EducationalInnovations.Application.Models.Events;

public class CreateEventDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Location { get; set; }
    public EventType Type { get; set; }
    public int OrganizerId { get; set; }
    public bool IsOnline { get; set; }
    public string RegistrationLink { get; set; }
}