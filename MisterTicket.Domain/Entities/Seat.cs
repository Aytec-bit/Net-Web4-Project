using MisterTicket.Domain.Enums;

namespace MisterTicket.Domain.Entities;

public class Seat
{
    public int Id { get; set; }
    public string SeatNumber { get; set; } = string.Empty; // Ex: "A12"
    public string Row { get; set; } = string.Empty; // Ex: "A", "B", "1", "2"
    public int Section { get; set; } // Section du stade
    public SeatStatus Status { get; set; } = SeatStatus.Available;

    // Coordonnées pour la carte interactive (optionnel)
    public int? PositionX { get; set; }
    public int? PositionY { get; set; }

    // Blocage temporaire
    public DateTime? TemporaryReservedUntil { get; set; }
    public int? TemporaryReservedByUserId { get; set; }

    // Foreign keys
    public int StadiumId { get; set; }
    public int PriceZoneId { get; set; }

    // Navigation properties
    public Stadium Stadium { get; set; } = null!;
    public PriceZone PriceZone { get; set; } = null!;
    public ICollection<ReservationSeat> ReservationSeats { get; set; } = new List<ReservationSeat>();
}
