using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MisterTicket.Application.DTOs.Reservation;
using MisterTicket.Application.Interfaces;

namespace MisterTicket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    [HttpPost]
    public async Task<ActionResult<ReservationDto>> CreateReservation([FromBody] CreateReservationDto createReservationDto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        try
        {
            var reservation = await _reservationService.CreateReservationAsync(createReservationDto, userId);
            return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, reservation);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReservationDetailsDto>> GetReservation(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var reservation = await _reservationService.GetReservationByIdAsync(id, userId);

        if (reservation == null)
            return NotFound(new { message = "Réservation non trouvée" });

        return Ok(reservation);
    }

    [HttpGet("code/{code}")]
    public async Task<ActionResult<ReservationDetailsDto>> GetReservationByCode(string code)
    {
        var reservation = await _reservationService.GetReservationByCodeAsync(code);

        if (reservation == null)
            return NotFound(new { message = "Réservation non trouvée" });

        return Ok(reservation);
    }

    [HttpGet("my-reservations")]
    public async Task<ActionResult<IEnumerable<ReservationDto>>> GetMyReservations()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var reservations = await _reservationService.GetUserReservationsAsync(userId);
        return Ok(reservations);
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> CancelReservation(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        try
        {
            var success = await _reservationService.CancelReservationAsync(id, userId);

            if (!success)
                return NotFound(new { message = "Réservation non trouvée" });

            return Ok(new { message = "Réservation annulée avec succès" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
