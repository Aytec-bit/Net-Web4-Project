using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MisterTicket.Application.DTOs.Seat;
using MisterTicket.Application.Interfaces;
using System.Security.Claims;

namespace MisterTicket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeatsController : ControllerBase
{
    private readonly ISeatService _seatService;

    public SeatsController(ISeatService seatService)
    {
        _seatService = seatService;
    }

    [HttpGet("event/{eventId}")]
    [AllowAnonymous]
    public async Task<ActionResult<SeatAvailabilityDto>> GetSeatAvailability(int eventId)
    {
        var availability = await _seatService.GetSeatAvailabilityForEventAsync(eventId);
        return Ok(availability);
    }

    [HttpGet("event/{eventId}/available")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<SeatDto>>> GetAvailableSeats(int eventId)
    {
        var seats = await _seatService.GetAvailableSeatsForEventAsync(eventId);
        return Ok(seats);
    }

    [HttpPost("temporary-reserve")]
    [Authorize]
    public async Task<ActionResult> TemporaryReserveSeats([FromBody] List<int> seatIds)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var success = await _seatService.TemporaryReserveSeatsAsync(seatIds, userId);

        if (!success)
            return BadRequest(new { message = "Un ou plusieurs sièges ne sont pas disponibles" });

        return Ok(new { message = "Sièges réservés temporairement" });
    }
}
