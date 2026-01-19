using MisterTicket.Application.DTOs.Event;

namespace MisterTicket.Application.Interfaces;

public interface IEventService
{
    Task<IEnumerable<EventDto>> GetAllEventsAsync();
    Task<IEnumerable<EventDto>> GetActiveEventsAsync();
    Task<IEnumerable<EventDto>> GetEventsByCategoryAsync(string category);
    Task<IEnumerable<EventDto>> GetEventsByOrganizerAsync(int organizerId);
    Task<EventDetailDto?> GetEventByIdAsync(int id);
    Task<EventDto> CreateEventAsync(CreateEventDto createEventDto, int organizerId);
    Task<EventDto?> UpdateEventAsync(int id, UpdateEventDto updateEventDto, int userId, bool isAdmin);
    Task<bool> DeleteEventAsync(int id, int userId, bool isAdmin);
    Task<bool> ToggleEventStatusAsync(int id, int userId, bool isAdmin);
}
