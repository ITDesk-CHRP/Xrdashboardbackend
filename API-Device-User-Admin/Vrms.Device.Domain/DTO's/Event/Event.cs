namespace Vrms.Device.Domain.DTO_s.Event;

public class SuccessDtoEvent
{
    public string? EventUniqId { get; set; }
    public string? EventTitle { get; set; }
}

public class EventDetailDto
{
    public string? EventUniqId { get; set; }
    public string? EventTitle { get; set; }
    public DateTime? StarteDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Description { get; set; }
    public int? TotalParticipates { get; set; } = 0;
    
    
}
public class EventCompleteDetailDto
{
    public string? EventUniqId { get; set; }
    public string? EventTitle { get; set; }
    public DateTime? StarteDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Description { get; set; }
    public int? TotalParticipates { get; set; } = 0;
    public List<EventParticipatesDetailDto>? Participates { get; set; }
    public string? EventCreatedBy { get; set; }
    
}

public class EventParticipatesDetailDto
{
    public string? EventUniqId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
   
}
