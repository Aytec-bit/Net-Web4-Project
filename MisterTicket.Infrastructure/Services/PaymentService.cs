using Microsoft.EntityFrameworkCore;
using MisterTicket.Application.DTOs.Payment;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Entities;
using MisterTicket.Domain.Enums;
using MisterTicket.Infrastructure.Data;

namespace MisterTicket.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly ApplicationDbContext _context;
    private readonly IReservationService _reservationService;
    private readonly ITicketService _ticketService;

    public PaymentService(
        ApplicationDbContext context,
        IReservationService reservationService,
        ITicketService ticketService)
    {
        _context = context;
        _reservationService = reservationService;
        _ticketService = ticketService;
    }

    public async Task<PaymentResultDto> ProcessPaymentAsync(CreatePaymentDto createPaymentDto, int userId)
    {
        // Vérifier la réservation
        var reservation = await _context.Reservations
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == createPaymentDto.ReservationId && r.UserId == userId);

        if (reservation == null)
        {
            return new PaymentResultDto
            {
                Success = false,
                Message = "Réservation non trouvée"
            };
        }

        if (reservation.Status != ReservationStatus.Pending)
        {
            return new PaymentResultDto
            {
                Success = false,
                Message = "Cette réservation ne peut pas être payée"
            };
        }

        if (reservation.ExpiresAt < DateTime.UtcNow)
        {
            return new PaymentResultDto
            {
                Success = false,
                Message = "Cette réservation a expiré"
            };
        }

        // Simulation du paiement (toujours réussi pour ce projet fictif)
        var paymentReference = GeneratePaymentReference();
        var transactionId = GenerateTransactionId();

        // Extraire les 4 derniers chiffres de la carte (si fournie)
        string? cardLastFour = null;
        if (!string.IsNullOrEmpty(createPaymentDto.CardNumber))
        {
            cardLastFour = createPaymentDto.CardNumber.Length >= 4
                ? createPaymentDto.CardNumber[^4..]
                : createPaymentDto.CardNumber;
        }

        // Créer le paiement
        var payment = new Payment
        {
            PaymentReference = paymentReference,
            ReservationId = reservation.Id,
            Amount = reservation.TotalAmount,
            PaymentMethod = createPaymentDto.PaymentMethod,
            Status = PaymentStatus.Completed,
            CreatedAt = DateTime.UtcNow,
            CompletedAt = DateTime.UtcNow,
            CardLastFourDigits = cardLastFour,
            TransactionId = transactionId
        };

        _context.Payments.Add(payment);

        // Mettre à jour la réservation
        reservation.PaymentId = payment.Id;

        await _context.SaveChangesAsync();

        // Confirmer la réservation
        await _reservationService.ConfirmReservationAsync(reservation.Id);

        // Générer les billets
        await _ticketService.GenerateTicketsForReservationAsync(reservation.Id);

        return new PaymentResultDto
        {
            Success = true,
            Message = "Paiement effectué avec succès",
            TransactionId = transactionId,
            Payment = new PaymentDto
            {
                Id = payment.Id,
                PaymentReference = payment.PaymentReference,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                Status = payment.Status,
                CreatedAt = payment.CreatedAt,
                CompletedAt = payment.CompletedAt,
                CardLastFourDigits = payment.CardLastFourDigits,
                TransactionId = payment.TransactionId
            }
        };
    }

    public async Task<PaymentDto?> GetPaymentByIdAsync(int id)
    {
        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.Id == id);

        if (payment == null)
            return null;

        return new PaymentDto
        {
            Id = payment.Id,
            PaymentReference = payment.PaymentReference,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            Status = payment.Status,
            CreatedAt = payment.CreatedAt,
            CompletedAt = payment.CompletedAt,
            CardLastFourDigits = payment.CardLastFourDigits,
            TransactionId = payment.TransactionId
        };
    }

    public async Task<PaymentDto?> GetPaymentByReferenceAsync(string reference)
    {
        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.PaymentReference == reference);

        if (payment == null)
            return null;

        return new PaymentDto
        {
            Id = payment.Id,
            PaymentReference = payment.PaymentReference,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            Status = payment.Status,
            CreatedAt = payment.CreatedAt,
            CompletedAt = payment.CompletedAt,
            CardLastFourDigits = payment.CardLastFourDigits,
            TransactionId = payment.TransactionId
        };
    }

    private static string GeneratePaymentReference()
    {
        return $"PAY-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..12].ToUpper()}";
    }

    private static string GenerateTransactionId()
    {
        return $"TXN{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(1000, 9999)}";
    }
}
