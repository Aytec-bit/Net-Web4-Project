using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MisterTicket.Application.Interfaces;
using MisterTicket.Infrastructure.Data;

namespace MisterTicket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ApplicationDbContext _context;

    public TicketsController(ITicketService ticketService, ApplicationDbContext context)
    {
        _ticketService = ticketService;
        _context = context;
    }

    [HttpGet("{ticketCode}")]
    public async Task<ActionResult> GetTicket(string ticketCode)
    {
        var ticket = await _ticketService.GetTicketByCodeAsync(ticketCode);

        if (ticket == null)
            return NotFound(new { message = "Billet non trouvé" });

        return Ok(new
        {
            ticket.TicketCode,
            ticket.IsUsed,
            ticket.UsedAt,
            ticket.GeneratedAt,
            EventName = ticket.Reservation.Event.Name,
            EventDate = ticket.Reservation.Event.EventDate,
            SeatNumber = ticket.Seat.SeatNumber,
            Row = ticket.Seat.Row,
            Section = ticket.Seat.Section
        });
    }

    [HttpGet("reservation/{reservationId}")]
    public async Task<ActionResult> GetReservationTickets(int reservationId)
    {
        var tickets = await _context.Tickets
            .Where(t => t.ReservationId == reservationId)
            .Select(t => new
            {
                t.Id,
                t.TicketCode,
                t.IsUsed,
                SeatNumber = t.Seat.SeatNumber,
                Row = t.Seat.Row,
                Section = t.Seat.Section
            })
            .ToListAsync();

        if (!tickets.Any())
            return NotFound(new { message = "Aucun billet trouvé pour cette réservation" });

        return Ok(tickets);
    }

    [HttpGet("{ticketId}/pdf")]
    public async Task<ActionResult> GetTicketPdf(int ticketId)
    {
        try
        {
            var pdfBytes = await _ticketService.GenerateTicketPdfAsync(ticketId);
            return File(pdfBytes, "application/pdf", $"Ticket-{ticketId}.pdf");
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{ticketCode}/validate")]
    [Authorize(Roles = "Organisateur,Admin")]
    public async Task<ActionResult> ValidateTicket(string ticketCode)
    {
        try
        {
            var success = await _ticketService.ValidateAndUseTicketAsync(ticketCode);

            if (!success)
                return NotFound(new { message = "Billet non trouvé" });

            return Ok(new { message = "Billet validé avec succès" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}