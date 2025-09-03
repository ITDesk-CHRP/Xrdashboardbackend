namespace Vrms.Customer.Domain.DTO_s.Event;

public class SuccessDtoEvent
{
    public string? EventId { get; set; }
    public string? EventTitle { get; set; }
}

public class EventDetailDto
{
    public string? eventId { get; set; }
    public string? eventTitle { get; set; }
    public DateTime? starteDate { get; set; }
    public DateTime? endDate { get; set; }
    public string? description { get; set; }
    public int? totalParticipates { get; set; } = 0;
    
    
}
public class EventCompleteDetailDto
{
    public string? eventId { get; set; }
    public string? eventTitle { get; set; }
    public DateTime? starteDate { get; set; }
    public DateTime? endDate { get; set; }
    public string? description { get; set; }
    public int? totalParticipates { get; set; } = 0;
    public List<EventParticipatesDetailDto>? participates { get; set; }
    public string? eventCreatedBy { get; set; }
    
}

public class EventParticipatesDetailDto
{
    public string? employeeGuid { get; set; }
    public string? firstName { get; set; }
    public string? lastName { get; set; }
   
}
