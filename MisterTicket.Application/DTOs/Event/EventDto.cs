namespace MisterTicket.Application.DTOs.Event;

public class EventDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public DateTime? DoorsOpenTime { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public int StadiumId { get; set; }
    public string StadiumName { get; set; } = string.Empty;
    public string OrganizerName { get; set; } = string.Empty;
    public int AvailableSeats { get; set; }
    public int TotalSeats { get; set; }
}

public class EventDetailDto : EventDto
{
    public StadiumInfoDto Stadium { get; set; } = new();
}

public class StadiumInfoDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int Capacity { get; set; }
}

public class CreateEventDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public DateTime? DoorsOpenTime { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int StadiumId { get; set; }
}

public class UpdateEventDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public DateTime? EventDate { get; set; }
    public DateTime? DoorsOpenTime { get; set; }
    public string? Category { get; set; }
    public string? ImageUrl { get; set; }
    public bool? IsActive { get; set; }
}
