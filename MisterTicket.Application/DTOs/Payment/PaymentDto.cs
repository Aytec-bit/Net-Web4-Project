using MisterTicket.Domain.Enums;

namespace MisterTicket.Application.DTOs.Payment;

public class CreatePaymentDto
{
    public int ReservationId { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? CardNumber { get; set; } // Carte fictive (sera masquée)
    public string? CardHolderName { get; set; }
}

public class PaymentDto
{
    public int Id { get; set; }
    public string PaymentReference { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? CardLastFourDigits { get; set; }
    public string? TransactionId { get; set; }
}

public class PaymentResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public PaymentDto? Payment { get; set; }
    public string? TransactionId { get; set; }
}
