using MisterTicket.Application.DTOs.Seat;

namespace MisterTicket.Application.Interfaces;

public interface ISeatService
{
    Task<SeatAvailabilityDto> GetSeatAvailabilityForEventAsync(int eventId);
    Task<IEnumerable<SeatDto>> GetAvailableSeatsForEventAsync(int eventId);
    Task<SeatDto?> GetSeatByIdAsync(int seatId);
    Task<bool> TemporaryReserveSeatsAsync(List<int> seatIds, int userId);
    Task ReleaseExpiredTemporaryReservationsAsync();
}
