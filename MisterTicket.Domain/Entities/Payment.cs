using MisterTicket.Domain.Enums;

namespace MisterTicket.Domain.Entities;

public class Payment
{
    public int Id { get; set; }
    public string PaymentReference { get; set; } = string.Empty; // Référence unique du paiement
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    // Informations de paiement fictif
    public string? CardLastFourDigits { get; set; }
    public string? TransactionId { get; set; }

    // Foreign keys
    public int ReservationId { get; set; }

    // Navigation properties
    public Reservation Reservation { get; set; } = null!;
}
