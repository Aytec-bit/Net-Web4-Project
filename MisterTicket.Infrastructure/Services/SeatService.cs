using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MisterTicket.Application.DTOs.Seat;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Enums;
using MisterTicket.Infrastructure.Data;

namespace MisterTicket.Infrastructure.Services;

public class SeatService : ISeatService
{
    private readonly ApplicationDbContext _context;
    private readonly int _temporaryReservationMinutes;

    public SeatService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _temporaryReservationMinutes = int.Parse(
            configuration["ReservationSettings:TemporaryReservationMinutes"] ?? "15");
    }

    public async Task<SeatAvailabilityDto> GetSeatAvailabilityForEventAsync(int eventId)
    {
        var eventEntity = await _context.Events
            .Include(e => e.Stadium)
            .ThenInclude(s => s.Seats)
            .ThenInclude(seat => seat.PriceZone)
            .FirstOrDefaultAsync(e => e.Id == eventId);

        if (eventEntity == null)
            throw new InvalidOperationException("Événement non trouvé");

        var seats = eventEntity.Stadium.Seats.Select(s => new SeatDto
        {
            Id = s.Id,
            SeatNumber = s.SeatNumber,
            Row = s.Row,
            Section = s.Section,
            Status = s.Status,
            PositionX = s.PositionX,
            PositionY = s.PositionY,
            Price = s.PriceZone.BasePrice,
            PriceZoneName = s.PriceZone.Name,
            ColorCode = s.PriceZone.ColorCode
        }).ToList();

        var sections = seats
            .GroupBy(s => s.Section)
            .ToDictionary(
                g => g.Key,
                g => new SectionInfoDto
                {
                    SectionNumber = g.Key,
                    TotalSeats = g.Count(),
                    AvailableSeats = g.Count(s => s.Status == SeatStatus.Available),
                    PriceZones = g.GroupBy(s => s.PriceZoneName)
                        .Select(pzg => new PriceZoneStatsDto
                        {
                            Name = pzg.Key,
                            ColorCode = pzg.First().ColorCode,
                            Price = pzg.First().Price,
                            TotalSeats = pzg.Count(),
                            AvailableSeats = pzg.Count(s => s.Status == SeatStatus.Available)
                        }).ToList()
                });

        return new SeatAvailabilityDto
        {
            EventId = eventId,
            Seats = seats,
            Sections = sections
        };
    }

    public async Task<IEnumerable<SeatDto>> GetAvailableSeatsForEventAsync(int eventId)
    {
        var eventEntity = await _context.Events
            .Include(e => e.Stadium)
            .FirstOrDefaultAsync(e => e.Id == eventId);

        if (eventEntity == null)
            throw new InvalidOperationException("Événement non trouvé");

        return await _context.Seats
            .Include(s => s.PriceZone)
            .Where(s => s.StadiumId == eventEntity.StadiumId && s.Status == SeatStatus.Available)
            .Select(s => new SeatDto
            {
                Id = s.Id,
                SeatNumber = s.SeatNumber,
                Row = s.Row,
                Section = s.Section,
                Status = s.Status,
                PositionX = s.PositionX,
                PositionY = s.PositionY,
                Price = s.PriceZone.BasePrice,
                PriceZoneName = s.PriceZone.Name,
                ColorCode = s.PriceZone.ColorCode
            })
            .ToListAsync();
    }

    public async Task<SeatDto?> GetSeatByIdAsync(int seatId)
    {
        return await _context.Seats
            .Include(s => s.PriceZone)
            .Where(s => s.Id == seatId)
            .Select(s => new SeatDto
            {
                Id = s.Id,
                SeatNumber = s.SeatNumber,
                Row = s.Row,
                Section = s.Section,
                Status = s.Status,
                PositionX = s.PositionX,
                PositionY = s.PositionY,
                Price = s.PriceZone.BasePrice,
                PriceZoneName = s.PriceZone.Name,
                ColorCode = s.PriceZone.ColorCode
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> TemporaryReserveSeatsAsync(List<int> seatIds, int userId)
    {
        var seats = await _context.Seats
            .Where(s => seatIds.Contains(s.Id))
            .ToListAsync();

        // Vérifier que tous les sièges sont disponibles
        if (seats.Any(s => s.Status != SeatStatus.Available))
            return false;

        var expirationTime = DateTime.UtcNow.AddMinutes(_temporaryReservationMinutes);

        foreach (var seat in seats)
        {
            seat.Status = SeatStatus.TemporaryReserved;
            seat.TemporaryReservedUntil = expirationTime;
            seat.TemporaryReservedByUserId = userId;
        }

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task ReleaseExpiredTemporaryReservationsAsync()
    {
        var expiredSeats = await _context.Seats
            .Where(s => s.Status == SeatStatus.TemporaryReserved
                     && s.TemporaryReservedUntil < DateTime.UtcNow)
            .ToListAsync();

        foreach (var seat in expiredSeats)
        {
            seat.Status = SeatStatus.Available;
            seat.TemporaryReservedUntil = null;
            seat.TemporaryReservedByUserId = null;
        }

        await _context.SaveChangesAsync();
    }
}
