using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MisterTicket.Application.DTOs.Reservation;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Entities;
using MisterTicket.Domain.Enums;
using MisterTicket.Infrastructure.Data;

namespace MisterTicket.Infrastructure.Services;

public class ReservationService : IReservationService
{
    private readonly ApplicationDbContext _context;
    private readonly int _temporaryReservationMinutes;

    public ReservationService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _temporaryReservationMinutes = int.Parse(
            configuration["ReservationSettings:TemporaryReservationMinutes"] ?? "15");
    }

    public async Task<ReservationDto> CreateReservationAsync(CreateReservationDto createReservationDto, int userId)
    {
        // Vérifier l'événement
        var eventEntity = await _context.Events
            .Include(e => e.Stadium)
            .FirstOrDefaultAsync(e => e.Id == createReservationDto.EventId);

        if (eventEntity == null)
            throw new InvalidOperationException("Événement non trouvé");

        if (!eventEntity.IsActive)
            throw new InvalidOperationException("Cet événement n'est pas actif");

        if (eventEntity.EventDate < DateTime.UtcNow)
            throw new InvalidOperationException("Cet événement est déjà passé");

        // Récupérer les sièges
        var seats = await _context.Seats
            .Include(s => s.PriceZone)
            .Where(s => createReservationDto.SeatIds.Contains(s.Id))
            .ToListAsync();

        if (seats.Count != createReservationDto.SeatIds.Count)
            throw new InvalidOperationException("Un ou plusieurs sièges sont invalides");

        // Vérifier que tous les sièges sont disponibles ou réservés temporairement par cet utilisateur
        foreach (var seat in seats)
        {
            if (seat.Status == SeatStatus.Reserved)
                throw new InvalidOperationException($"Le siège {seat.SeatNumber} est déjà réservé");

            if (seat.Status == SeatStatus.TemporaryReserved && seat.TemporaryReservedByUserId != userId)
                throw new InvalidOperationException($"Le siège {seat.SeatNumber} est en cours de réservation par un autre utilisateur");
        }

        // Calculer le montant total
        decimal totalAmount = seats.Sum(s => s.PriceZone.BasePrice);

        // Créer la réservation
        var reservation = new Reservation
        {
            ReservationCode = GenerateReservationCode(),
            UserId = userId,
            EventId = createReservationDto.EventId,
            Status = ReservationStatus.Pending,
            TotalAmount = totalAmount,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_temporaryReservationMinutes)
        };

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        // Créer les liens réservation-sièges
        foreach (var seat in seats)
        {
            var reservationSeat = new ReservationSeat
            {
                ReservationId = reservation.Id,
                SeatId = seat.Id,
                Price = seat.PriceZone.BasePrice
            };

            _context.ReservationSeats.Add(reservationSeat);

            // Mettre à jour le statut du siège
            seat.Status = SeatStatus.TemporaryReserved;
            seat.TemporaryReservedUntil = reservation.ExpiresAt;
            seat.TemporaryReservedByUserId = userId;
        }

        await _context.SaveChangesAsync();

        return await GetReservationDtoByIdAsync(reservation.Id);
    }

    public async Task<ReservationDetailsDto?> GetReservationByIdAsync(int id, int userId)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Event)
            .ThenInclude(e => e.Stadium)
            .Include(r => r.ReservationSeats)
            .ThenInclude(rs => rs.Seat)
            .Include(r => r.Payment)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (reservation == null)
            return null;

        return MapToReservationDetailsDto(reservation);
    }

    public async Task<ReservationDetailsDto?> GetReservationByCodeAsync(string code)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Event)
            .ThenInclude(e => e.Stadium)
            .Include(r => r.ReservationSeats)
            .ThenInclude(rs => rs.Seat)
            .Include(r => r.Payment)
            .FirstOrDefaultAsync(r => r.ReservationCode == code);

        if (reservation == null)
            return null;

        return MapToReservationDetailsDto(reservation);
    }

    public async Task<IEnumerable<ReservationDto>> GetUserReservationsAsync(int userId)
    {
        return await _context.Reservations
            .Include(r => r.Event)
            .ThenInclude(e => e.Stadium)
            .Include(r => r.ReservationSeats)
            .ThenInclude(rs => rs.Seat)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => MapToReservationDto(r))
            .ToListAsync();
    }

    public async Task<bool> CancelReservationAsync(int id, int userId)
    {
        var reservation = await _context.Reservations
            .Include(r => r.ReservationSeats)
            .ThenInclude(rs => rs.Seat)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (reservation == null)
            return false;

        if (reservation.Status == ReservationStatus.Paid)
            throw new InvalidOperationException("Impossible d'annuler une réservation déjà payée");

        if (reservation.Status == ReservationStatus.Cancelled)
            throw new InvalidOperationException("Cette réservation est déjà annulée");

        reservation.Status = ReservationStatus.Cancelled;
        reservation.CancelledAt = DateTime.UtcNow;

        // Libérer les sièges
        foreach (var reservationSeat in reservation.ReservationSeats)
        {
            reservationSeat.Seat.Status = SeatStatus.Available;
            reservationSeat.Seat.TemporaryReservedUntil = null;
            reservationSeat.Seat.TemporaryReservedByUserId = null;
        }

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<ReservationDto?> ConfirmReservationAsync(int reservationId)
    {
        var reservation = await _context.Reservations
            .Include(r => r.ReservationSeats)
            .ThenInclude(rs => rs.Seat)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation == null)
            return null;

        reservation.Status = ReservationStatus.Paid;
        reservation.ConfirmedAt = DateTime.UtcNow;

        // Mettre à jour le statut des sièges
        foreach (var reservationSeat in reservation.ReservationSeats)
        {
            reservationSeat.Seat.Status = SeatStatus.Reserved;
            reservationSeat.Seat.TemporaryReservedUntil = null;
        }

        await _context.SaveChangesAsync();

        return await GetReservationDtoByIdAsync(reservation.Id);
    }

    public async Task ProcessExpiredReservationsAsync()
    {
        var expiredReservations = await _context.Reservations
            .Include(r => r.ReservationSeats)
            .ThenInclude(rs => rs.Seat)
            .Where(r => r.Status == ReservationStatus.Pending && r.ExpiresAt < DateTime.UtcNow)
            .ToListAsync();

        foreach (var reservation in expiredReservations)
        {
            reservation.Status = ReservationStatus.Expired;

            // Libérer les sièges
            foreach (var reservationSeat in reservation.ReservationSeats)
            {
                reservationSeat.Seat.Status = SeatStatus.Available;
                reservationSeat.Seat.TemporaryReservedUntil = null;
                reservationSeat.Seat.TemporaryReservedByUserId = null;
            }
        }

        await _context.SaveChangesAsync();
    }

    private async Task<ReservationDto> GetReservationDtoByIdAsync(int id)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Event)
            .ThenInclude(e => e.Stadium)
            .Include(r => r.ReservationSeats)
            .ThenInclude(rs => rs.Seat)
            .FirstAsync(r => r.Id == id);

        return MapToReservationDto(reservation);
    }

    private static ReservationDto MapToReservationDto(Reservation r)
    {
        return new ReservationDto
        {
            Id = r.Id,
            ReservationCode = r.ReservationCode,
            Status = r.Status,
            TotalAmount = r.TotalAmount,
            CreatedAt = r.CreatedAt,
            ExpiresAt = r.ExpiresAt,
            ConfirmedAt = r.ConfirmedAt,
            EventName = r.Event.Name,
            EventDate = r.Event.EventDate,
            StadiumName = r.Event.Stadium.Name,
            Seats = r.ReservationSeats.Select(rs => new ReservedSeatDto
            {
                SeatId = rs.SeatId,
                SeatNumber = rs.Seat.SeatNumber,
                Row = rs.Seat.Row,
                Section = rs.Seat.Section,
                Price = rs.Price
            }).ToList()
        };
    }

    private static ReservationDetailsDto MapToReservationDetailsDto(Reservation r)
    {
        return new ReservationDetailsDto
        {
            Id = r.Id,
            ReservationCode = r.ReservationCode,
            Status = r.Status,
            TotalAmount = r.TotalAmount,
            CreatedAt = r.CreatedAt,
            ExpiresAt = r.ExpiresAt,
            ConfirmedAt = r.ConfirmedAt,
            EventName = r.Event.Name,
            EventDate = r.Event.EventDate,
            StadiumName = r.Event.Stadium.Name,
            Seats = r.ReservationSeats.Select(rs => new ReservedSeatDto
            {
                SeatId = rs.SeatId,
                SeatNumber = rs.Seat.SeatNumber,
                Row = rs.Seat.Row,
                Section = rs.Seat.Section,
                Price = rs.Price
            }).ToList(),
            HasPayment = r.Payment != null,
            Payment = r.Payment != null ? new PaymentInfoDto
            {
                PaymentReference = r.Payment.PaymentReference,
                Status = r.Payment.Status,
                PaymentMethod = r.Payment.PaymentMethod,
                CompletedAt = r.Payment.CompletedAt
            } : null
        };
    }

    private static string GenerateReservationCode()
    {
        return $"RES-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
    }
}
