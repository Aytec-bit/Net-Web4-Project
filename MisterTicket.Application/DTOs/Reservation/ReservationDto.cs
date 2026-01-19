using MisterTicket.Domain.Enums;

namespace MisterTicket.Application.DTOs.Reservation;

public class ReservationDto
{
    public int Id { get; set; }
    public string ReservationCode { get; set; } = string.Empty;
    public ReservationStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public string EventName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string StadiumName { get; set; } = string.Empty;
    public List<ReservedSeatDto> Seats { get; set; } = new();
}

public class ReservedSeatDto
{
    public int SeatId { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string Row { get; set; } = string.Empty;
    public int Section { get; set; }
    public decimal Price { get; set; }
}

public class CreateReservationDto
{
    public int EventId { get; set; }
    public List<int> SeatIds { get; set; } = new();
}

public class ReservationDetailsDto : ReservationDto
{
    public bool HasPayment { get; set; }
    public PaymentInfoDto? Payment { get; set; }
}

public class PaymentInfoDto
{
    public string PaymentReference { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public DateTime? CompletedAt { get; set; }
}
