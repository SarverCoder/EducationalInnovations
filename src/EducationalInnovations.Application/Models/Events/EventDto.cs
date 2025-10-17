namespace EducationalInnovations.Application.Models.Events;

public class EventDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Location { get; set; }
    public string Type { get; set; }
    public int OrganizerId { get; set; }
    public bool IsOnline { get; set; }
    public string RegistrationLink { get; set; }
}