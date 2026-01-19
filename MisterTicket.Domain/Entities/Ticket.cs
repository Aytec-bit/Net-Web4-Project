namespace MisterTicket.Domain.Entities;

public class Ticket
{
    public int Id { get; set; }
    public string TicketCode { get; set; } = string.Empty; // Code unique du billet (pour QR code)
    public string QRCodeData { get; set; } = string.Empty; // Données encodées dans le QR code
    public byte[]? QRCodeImage { get; set; } // Image du QR code en bytes
    public byte[]? PdfDocument { get; set; } // Document PDF du billet
    public DateTime GeneratedAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public DateTime? UsedAt { get; set; }

    // Foreign keys
    public int ReservationId { get; set; }
    public int SeatId { get; set; }

    // Navigation properties
    public Reservation Reservation { get; set; } = null!;
    public Seat Seat { get; set; } = null!;
}
