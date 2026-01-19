using Microsoft.EntityFrameworkCore;
using MisterTicket.Application.DTOs.Stadium;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Entities;
using MisterTicket.Infrastructure.Data;

namespace MisterTicket.Infrastructure.Services;

public class StadiumService : IStadiumService
{
    private readonly ApplicationDbContext _context;

    public StadiumService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StadiumDto>> GetAllStadiumsAsync()
    {
        return await _context.Stadiums
            .Include(s => s.PriceZones)
            .Select(s => MapToStadiumDto(s))
            .ToListAsync();
    }

    public async Task<StadiumDto?> GetStadiumByIdAsync(int id)
    {
        var stadium = await _context.Stadiums
            .Include(s => s.PriceZones)
            .FirstOrDefaultAsync(s => s.Id == id);

        return stadium == null ? null : MapToStadiumDto(stadium);
    }

    public async Task<StadiumDto> CreateStadiumAsync(CreateStadiumDto createStadiumDto)
    {
        var stadium = new Stadium
        {
            Name = createStadiumDto.Name,
            Address = createStadiumDto.Address,
            City = createStadiumDto.City,
            Country = createStadiumDto.Country,
            Capacity = createStadiumDto.Capacity,
            Description = createStadiumDto.Description,
            ImageUrl = createStadiumDto.ImageUrl,
            CreatedAt = DateTime.UtcNow
        };

        _context.Stadiums.Add(stadium);
        await _context.SaveChangesAsync();

        // Ajouter les zones tarifaires
        var priceZones = new List<PriceZone>();
        foreach (var priceZoneDto in createStadiumDto.PriceZones)
        {
            var priceZone = new PriceZone
            {
                Name = priceZoneDto.Name,
                ColorCode = priceZoneDto.ColorCode,
                BasePrice = priceZoneDto.BasePrice,
                Description = priceZoneDto.Description,
                StadiumId = stadium.Id
            };

            _context.PriceZones.Add(priceZone);
            priceZones.Add(priceZone);
        }

        await _context.SaveChangesAsync();

        // Générer automatiquement les sièges pour le nouveau stade
        // Créer 100 sièges par zone tarifaire (10 rangées × 10 sièges)
        var seats = new List<Seat>();
        int section = 1;

        foreach (var priceZone in priceZones)
        {
            for (int row = 1; row <= 10; row++)
            {
                for (int seat = 1; seat <= 10; seat++)
                {
                    seats.Add(new Seat
                    {
                        SeatNumber = $"{seat}",
                        Row = $"{row}",
                        Section = section,
                        Status = Domain.Enums.SeatStatus.Available,
                        StadiumId = stadium.Id,
                        PriceZoneId = priceZone.Id,
                        PositionX = seat * 30,
                        PositionY = row * 30
                    });
                }
            }
            section++;
        }

        _context.Seats.AddRange(seats);
        await _context.SaveChangesAsync();

        return await GetStadiumByIdAsync(stadium.Id)
            ?? throw new InvalidOperationException("Erreur lors de la création du stade");
    }

    public async Task<StadiumDto?> UpdateStadiumAsync(int id, CreateStadiumDto updateStadiumDto)
    {
        var stadium = await _context.Stadiums
            .Include(s => s.PriceZones)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (stadium == null)
            return null;

        // Mettre à jour les informations du stade
        stadium.Name = updateStadiumDto.Name;
        stadium.Address = updateStadiumDto.Address;
        stadium.City = updateStadiumDto.City;
        stadium.Country = updateStadiumDto.Country;
        stadium.Capacity = updateStadiumDto.Capacity;
        stadium.Description = updateStadiumDto.Description;
        stadium.ImageUrl = updateStadiumDto.ImageUrl;
        stadium.UpdatedAt = DateTime.UtcNow;

        // ⭐ MISE À JOUR DES ZONES TARIFAIRES ⭐
        if (updateStadiumDto.PriceZones != null && updateStadiumDto.PriceZones.Any())
        {
            // Récupérer les IDs des zones dans le DTO
            var dtoZoneIds = updateStadiumDto.PriceZones
                .Where(pz => pz.Id > 0)
                .Select(pz => pz.Id)
                .ToList();

            // Supprimer les zones qui ne sont plus dans le DTO
            var zonesToDelete = stadium.PriceZones
                .Where(pz => !dtoZoneIds.Contains(pz.Id))
                .ToList();

            foreach (var zone in zonesToDelete)
            {
                // Supprimer les sièges de cette zone d'abord
                var seatsToDelete = await _context.Seats
                    .Where(s => s.PriceZoneId == zone.Id)
                    .ToListAsync();
                _context.Seats.RemoveRange(seatsToDelete);

                _context.PriceZones.Remove(zone);
            }

            // Mettre à jour ou créer les zones
            foreach (var zoneDto in updateStadiumDto.PriceZones)
            {
                if (zoneDto.Id > 0)
                {
                    // ⭐ Mise à jour d'une zone existante
                    var existingZone = stadium.PriceZones
                        .FirstOrDefault(pz => pz.Id == zoneDto.Id);

                    if (existingZone != null)
                    {
                        existingZone.Name = zoneDto.Name;
                        existingZone.ColorCode = zoneDto.ColorCode;
                        existingZone.BasePrice = zoneDto.BasePrice;
                        existingZone.Description = zoneDto.Description;
                    }
                }
                else
                {
                    // ⭐ Création d'une nouvelle zone
                    var newZone = new PriceZone
                    {
                        Name = zoneDto.Name,
                        ColorCode = zoneDto.ColorCode,
                        BasePrice = zoneDto.BasePrice,
                        Description = zoneDto.Description,
                        StadiumId = stadium.Id
                    };

                    _context.PriceZones.Add(newZone);
                    await _context.SaveChangesAsync(); // Pour obtenir l'ID de la zone

                    // Générer des sièges pour la nouvelle zone (10x10 = 100 sièges)
                    var seats = new List<Seat>();
                    for (int row = 1; row <= 10; row++)
                    {
                        for (int seat = 1; seat <= 10; seat++)
                        {
                            seats.Add(new Seat
                            {
                                SeatNumber = $"{seat}",
                                Row = $"{row}",
                                Section = stadium.PriceZones.Count,
                                Status = Domain.Enums.SeatStatus.Available,
                                StadiumId = stadium.Id,
                                PriceZoneId = newZone.Id,
                                PositionX = seat * 30,
                                PositionY = row * 30
                            });
                        }
                    }
                    _context.Seats.AddRange(seats);
                }
            }
        }

        await _context.SaveChangesAsync();

        return MapToStadiumDto(stadium);
    }

    public async Task<bool> DeleteStadiumAsync(int id)
    {
        var stadium = await _context.Stadiums.FindAsync(id);

        if (stadium == null)
            return false;

        // SUPPRESSION EN CASCADE
        // Récupérer tous les événements du stade
        var events = await _context.Events
            .Where(e => e.StadiumId == id)
            .ToListAsync();

        if (events.Any())
        {
            foreach (var evt in events)
            {
                // 1. Supprimer les ReservationSeats liés aux réservations de cet événement
                var reservationSeats = await _context.Set<ReservationSeat>()
                    .Where(rs => rs.Reservation.EventId == evt.Id)
                    .ToListAsync();
                _context.Set<ReservationSeat>().RemoveRange(reservationSeats);

                // 2. Supprimer les billets
                var tickets = await _context.Tickets
                    .Where(t => t.Reservation.EventId == evt.Id)
                    .ToListAsync();
                _context.Tickets.RemoveRange(tickets);

                // 3. Supprimer les paiements
                var payments = await _context.Payments
                    .Where(p => p.Reservation.EventId == evt.Id)
                    .ToListAsync();
                _context.Payments.RemoveRange(payments);

                // 4. Supprimer les réservations
                var reservations = await _context.Reservations
                    .Where(r => r.EventId == evt.Id)
                    .ToListAsync();
                _context.Reservations.RemoveRange(reservations);
            }

            // 5. Supprimer tous les événements
            _context.Events.RemoveRange(events);
        }

        // Supprimer les sièges du stade (pas liés aux événements)
        var stadiumSeats = await _context.Seats
            .Where(s => s.StadiumId == id)
            .ToListAsync();
        _context.Seats.RemoveRange(stadiumSeats);

        // Supprimer les zones de prix du stade
        var priceZones = await _context.PriceZones
            .Where(pz => pz.StadiumId == id)
            .ToListAsync();
        _context.PriceZones.RemoveRange(priceZones);

        // Enfin, supprimer le stade
        _context.Stadiums.Remove(stadium);

        await _context.SaveChangesAsync();

        return true;
    }

    private static StadiumDto MapToStadiumDto(Stadium s)
    {
        return new StadiumDto
        {
            Id = s.Id,
            Name = s.Name,
            Address = s.Address,
            City = s.City,
            Country = s.Country,
            Capacity = s.Capacity,
            Description = s.Description,
            ImageUrl = s.ImageUrl,
            PriceZones = s.PriceZones.Select(pz => new PriceZoneDto
            {
                Id = pz.Id,
                Name = pz.Name,
                ColorCode = pz.ColorCode,
                BasePrice = pz.BasePrice,
                Description = pz.Description
            }).ToList()
        };
    }
}