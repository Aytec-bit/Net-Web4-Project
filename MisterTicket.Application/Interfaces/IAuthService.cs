using MisterTicket.Application.DTOs.Auth;

namespace MisterTicket.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<bool> UserExistsAsync(string email);
}
