using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MisterTicket.Application.DTOs.Event;
using MisterTicket.Application.Interfaces;

namespace MisterTicket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<EventDto>>> GetAllEvents()
    {
        var events = await _eventService.GetActiveEventsAsync();
        return Ok(events);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<EventDetailDto>> GetEvent(int id)
    {
        var eventDto = await _eventService.GetEventByIdAsync(id);
        if (eventDto == null)
            return NotFound(new { message = "Événement non trouvé" });

        return Ok(eventDto);
    }

    [HttpGet("category/{category}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<EventDto>>> GetEventsByCategory(string category)
    {
        var events = await _eventService.GetEventsByCategoryAsync(category);
        return Ok(events);
    }

    [HttpGet("my-events")]
    [Authorize(Roles = "Organisateur,Admin")]
    public async Task<ActionResult<IEnumerable<EventDto>>> GetMyEvents()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var events = await _eventService.GetEventsByOrganizerAsync(userId);
        return Ok(events);
    }

    [HttpPost]
    [Authorize(Roles = "Organisateur,Admin")]
    public async Task<ActionResult<EventDto>> CreateEvent([FromBody] CreateEventDto createEventDto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var eventDto = await _eventService.CreateEventAsync(createEventDto, userId);
        return CreatedAtAction(nameof(GetEvent), new { id = eventDto.Id }, eventDto);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Organisateur,Admin")]
    public async Task<ActionResult<EventDto>> UpdateEvent(int id, [FromBody] UpdateEventDto updateEventDto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        var isAdmin = userRole == "Admin";

        var eventDto = await _eventService.UpdateEventAsync(id, updateEventDto, userId, isAdmin);

        if (eventDto == null)
            return NotFound(new { message = "Événement non trouvé ou accès refusé" });

        return Ok(eventDto);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Organisateur,Admin")]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        var isAdmin = userRole == "Admin";

        var success = await _eventService.DeleteEventAsync(id, userId, isAdmin);

        if (!success)
            return NotFound(new { message = "Événement non trouvé ou accès refusé" });

        return NoContent();
    }
}
