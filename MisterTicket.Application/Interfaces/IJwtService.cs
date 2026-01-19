using MisterTicket.Domain.Entities;

namespace MisterTicket.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
    int? ValidateToken(string token);
}
