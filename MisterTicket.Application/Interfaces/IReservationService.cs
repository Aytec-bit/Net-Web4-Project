using MisterTicket.Application.DTOs.Reservation;

namespace MisterTicket.Application.Interfaces;

public interface IReservationService
{
    Task<ReservationDto> CreateReservationAsync(CreateReservationDto createReservationDto, int userId);
    Task<ReservationDetailsDto?> GetReservationByIdAsync(int id, int userId);
    Task<ReservationDetailsDto?> GetReservationByCodeAsync(string code);
    Task<IEnumerable<ReservationDto>> GetUserReservationsAsync(int userId);
    Task<bool> CancelReservationAsync(int id, int userId);
    Task<ReservationDto?> ConfirmReservationAsync(int reservationId);
    Task ProcessExpiredReservationsAsync();
}
