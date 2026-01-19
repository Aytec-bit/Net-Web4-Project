using MisterTicket.Domain.Entities;

namespace MisterTicket.Application.Interfaces;

public interface ITicketService
{
    Task<List<Ticket>> GenerateTicketsForReservationAsync(int reservationId);
    Task<Ticket?> GetTicketByCodeAsync(string ticketCode);
    Task<byte[]> GenerateTicketPdfAsync(int ticketId);
    Task<bool> ValidateAndUseTicketAsync(string ticketCode);
}
