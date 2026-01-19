using MisterTicket.Application.DTOs.Payment;

namespace MisterTicket.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentResultDto> ProcessPaymentAsync(CreatePaymentDto createPaymentDto, int userId);
    Task<PaymentDto?> GetPaymentByIdAsync(int id);
    Task<PaymentDto?> GetPaymentByReferenceAsync(string reference);
}
