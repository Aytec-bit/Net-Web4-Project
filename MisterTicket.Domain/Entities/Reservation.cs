using MisterTicket.Domain.Enums;

namespace MisterTicket.Domain.Entities;

public class Reservation
{
    public int Id { get; set; }
    public string ReservationCode { get; set; } = string.Empty; // Code unique de réservation
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; } // Date d'expiration de la réservation temporaire
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    // Foreign keys
    public int UserId { get; set; }
    public int EventId { get; set; }
    public int? PaymentId { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Event Event { get; set; } = null!;
    public Payment? Payment { get; set; }
    public ICollection<ReservationSeat> ReservationSeats { get; set; } = new List<ReservationSeat>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
