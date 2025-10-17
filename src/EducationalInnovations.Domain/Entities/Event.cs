using EducationalInnovations.Domain.Common;
using EducationalInnovations.Domain.Enums;

namespace EducationalInnovations.Domain.Entities;

public class Event : BaseClass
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

    // Navigation properties
    public virtual User Organizer { get; set; }
}