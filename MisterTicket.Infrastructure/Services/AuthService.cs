using Microsoft.EntityFrameworkCore;
using MisterTicket.Application.DTOs.Auth;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Entities;
using MisterTicket.Infrastructure.Data;

namespace MisterTicket.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtService _jwtService;

    public AuthService(ApplicationDbContext context, IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        // Vérifier si l'utilisateur existe déjà
        if (await UserExistsAsync(registerDto.Email))
        {
            throw new InvalidOperationException("Un utilisateur avec cet email existe déjà");
        }

        // Hash du mot de passe
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

        // Créer le nouvel utilisateur
        var user = new User
        {
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            Email = registerDto.Email,
            PasswordHash = passwordHash,
            Role = registerDto.Role,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Générer le token JWT
        var token = _jwtService.GenerateToken(user);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        // Trouver l'utilisateur par email
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

        if (user == null)
        {
            throw new InvalidOperationException("Email ou mot de passe incorrect");
        }

        if (!user.IsActive)
        {
            throw new InvalidOperationException("Ce compte est désactivé");
        }

        // Vérifier le mot de passe
        if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            throw new InvalidOperationException("Email ou mot de passe incorrect");
        }

        // Mettre à jour la dernière connexion
        user.LastLogin = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Générer le token JWT
        var token = _jwtService.GenerateToken(user);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };
    }

    public async Task<bool> UserExistsAsync(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }
}
