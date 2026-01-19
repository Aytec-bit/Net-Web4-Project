namespace MisterTicket.Domain.Entities;

// Table de jonction entre Reservation et Seat (relation many-to-many)
public class ReservationSeat
{
    public int Id { get; set; }
    public decimal Price { get; set; } // Prix au moment de la réservation

    // Foreign keys
    public int ReservationId { get; set; }
    public int SeatId { get; set; }

    // Navigation properties
    public Reservation Reservation { get; set; } = null!;
    public Seat Seat { get; set; } = null!;
}
