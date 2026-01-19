using MisterTicket.Domain.Enums;

namespace MisterTicket.Application.DTOs.Seat;

public class SeatDto
{
    public int Id { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string Row { get; set; } = string.Empty;
    public int Section { get; set; }
    public SeatStatus Status { get; set; }
    public int? PositionX { get; set; }
    public int? PositionY { get; set; }
    public decimal Price { get; set; }
    public string PriceZoneName { get; set; } = string.Empty;
    public string ColorCode { get; set; } = string.Empty;
}

public class SeatAvailabilityDto
{
    public int EventId { get; set; }
    public List<SeatDto> Seats { get; set; } = new();
    public Dictionary<int, SectionInfoDto> Sections { get; set; } = new();
}

public class SectionInfoDto
{
    public int SectionNumber { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeats { get; set; }
    public List<PriceZoneStatsDto> PriceZones { get; set; } = new();
}

public class PriceZoneStatsDto
{
    public int PriceZoneId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ColorCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeats { get; set; }
}
