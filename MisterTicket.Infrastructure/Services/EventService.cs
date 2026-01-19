using Microsoft.EntityFrameworkCore;
using MisterTicket.Application.DTOs.Event;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Entities;
using MisterTicket.Domain.Enums;
using MisterTicket.Infrastructure.Data;

namespace MisterTicket.Infrastructure.Services;

public class EventService : IEventService
{
    private readonly ApplicationDbContext _context;

    public EventService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EventDto>> GetAllEventsAsync()
    {
        return await _context.Events
            .Include(e => e.Stadium)
            .Include(e => e.Organizer)
            .Select(e => MapToEventDto(e))
            .ToListAsync();
    }

    public async Task<IEnumerable<EventDto>> GetActiveEventsAsync()
    {
        return await _context.Events
            .Include(e => e.Stadium)
            .Include(e => e.Organizer)
            .Where(e => e.IsActive && e.EventDate > DateTime.UtcNow)
            .Select(e => MapToEventDto(e))
            .ToListAsync();
    }

    public async Task<IEnumerable<EventDto>> GetEventsByCategoryAsync(string category)
    {
        return await _context.Events
            .Include(e => e.Stadium)
            .Include(e => e.Organizer)
            .Where(e => e.Category == category && e.IsActive)
            .Select(e => MapToEventDto(e))
            .ToListAsync();
    }

    public async Task<IEnumerable<EventDto>> GetEventsByOrganizerAsync(int organizerId)
    {
        return await _context.Events
            .Include(e => e.Stadium)
            .Include(e => e.Organizer)
            .Where(e => e.OrganizerId == organizerId)
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => MapToEventDto(e))
            .ToListAsync();
    }

    public async Task<EventDetailDto?> GetEventByIdAsync(int id)
    {
        var eventEntity = await _context.Events
            .Include(e => e.Stadium)
            .Include(e => e.Organizer)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (eventEntity == null)
            return null;

        var totalSeats = await _context.Seats
            .Where(s => s.StadiumId == eventEntity.StadiumId)
            .CountAsync();

        var availableSeats = await _context.Seats
            .Where(s => s.StadiumId == eventEntity.StadiumId && s.Status == SeatStatus.Available)
            .CountAsync();

        return new EventDetailDto
        {
            Id = eventEntity.Id,
            Name = eventEntity.Name,
            Description = eventEntity.Description,
            EventDate = eventEntity.EventDate,
            DoorsOpenTime = eventEntity.DoorsOpenTime,
            Category = eventEntity.Category,
            ImageUrl = eventEntity.ImageUrl,
            IsActive = eventEntity.IsActive,
            StadiumId = eventEntity.StadiumId,
            StadiumName = eventEntity.Stadium.Name,
            OrganizerName = $"{eventEntity.Organizer.FirstName} {eventEntity.Organizer.LastName}",
            AvailableSeats = availableSeats,
            TotalSeats = totalSeats,
            Stadium = new StadiumInfoDto
            {
                Id = eventEntity.Stadium.Id,
                Name = eventEntity.Stadium.Name,
                City = eventEntity.Stadium.City,
                Capacity = eventEntity.Stadium.Capacity
            }
        };
    }

    public async Task<EventDto> CreateEventAsync(CreateEventDto createEventDto, int organizerId)
    {
        var stadium = await _context.Stadiums.FindAsync(createEventDto.StadiumId);
        if (stadium == null)
            throw new InvalidOperationException("Stade non trouvé");

        var eventEntity = new Event
        {
            Name = createEventDto.Name,
            Description = createEventDto.Description,
            EventDate = createEventDto.EventDate,
            DoorsOpenTime = createEventDto.DoorsOpenTime,
            Category = createEventDto.Category,
            ImageUrl = createEventDto.ImageUrl,
            StadiumId = createEventDto.StadiumId,
            OrganizerId = organizerId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Events.Add(eventEntity);
        await _context.SaveChangesAsync();

        return await GetEventDtoByIdAsync(eventEntity.Id);
    }

    public async Task<EventDto?> UpdateEventAsync(int id, UpdateEventDto updateEventDto, int userId, bool isAdmin)
    {
        var eventEntity = isAdmin
            ? await _context.Events.FirstOrDefaultAsync(e => e.Id == id)
            : await _context.Events.FirstOrDefaultAsync(e => e.Id == id && e.OrganizerId == userId);

        if (eventEntity == null)
            return null;

        if (updateEventDto.Name != null) eventEntity.Name = updateEventDto.Name;
        if (updateEventDto.Description != null) eventEntity.Description = updateEventDto.Description;
        if (updateEventDto.EventDate.HasValue) eventEntity.EventDate = updateEventDto.EventDate.Value;
        if (updateEventDto.DoorsOpenTime.HasValue) eventEntity.DoorsOpenTime = updateEventDto.DoorsOpenTime;
        if (updateEventDto.Category != null) eventEntity.Category = updateEventDto.Category;
        if (updateEventDto.ImageUrl != null) eventEntity.ImageUrl = updateEventDto.ImageUrl;
        if (updateEventDto.IsActive.HasValue) eventEntity.IsActive = updateEventDto.IsActive.Value;

        eventEntity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetEventDtoByIdAsync(eventEntity.Id);
    }

    public async Task<bool> DeleteEventAsync(int id, int userId, bool isAdmin)
    {
        var eventEntity = isAdmin
            ? await _context.Events.FirstOrDefaultAsync(e => e.Id == id)
            : await _context.Events.FirstOrDefaultAsync(e => e.Id == id && e.OrganizerId == userId);

        if (eventEntity == null)
            return false;

        // Vérifier s'il y a des réservations
        var hasReservations = await _context.Reservations
            .AnyAsync(r => r.EventId == id && r.Status != ReservationStatus.Cancelled);

        if (hasReservations)
            throw new InvalidOperationException("Impossible de supprimer un événement avec des réservations actives");

        _context.Events.Remove(eventEntity);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ToggleEventStatusAsync(int id, int userId, bool isAdmin)
    {
        var eventEntity = isAdmin
            ? await _context.Events.FirstOrDefaultAsync(e => e.Id == id)
            : await _context.Events.FirstOrDefaultAsync(e => e.Id == id && e.OrganizerId == userId);

        if (eventEntity == null)
            return false;

        eventEntity.IsActive = !eventEntity.IsActive;
        eventEntity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    private async Task<EventDto> GetEventDtoByIdAsync(int id)
    {
        var eventEntity = await _context.Events
            .Include(e => e.Stadium)
            .Include(e => e.Organizer)
            .FirstAsync(e => e.Id == id);

        return MapToEventDto(eventEntity);
    }

    private static EventDto MapToEventDto(Event e)
    {
        return new EventDto
        {
            Id = e.Id,
            Name = e.Name,
            Description = e.Description,
            EventDate = e.EventDate,
            DoorsOpenTime = e.DoorsOpenTime,
            Category = e.Category,
            ImageUrl = e.ImageUrl,
            IsActive = e.IsActive,
            StadiumId = e.StadiumId,
            StadiumName = e.Stadium.Name,
            OrganizerName = $"{e.Organizer.FirstName} {e.Organizer.LastName}"
        };
    }
}
