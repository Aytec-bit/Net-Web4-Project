using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MisterTicket.Infrastructure.Data;
using System.Security.Claims;

namespace MisterTicket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UsersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Users
    [HttpGet]
    public async Task<ActionResult> GetAllUsers()
    {
        var users = await _context.Users
            .Select(u => new
            {
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email,
                u.Role,
                u.CreatedAt,
                ReservationCount = _context.Reservations.Count(r => r.UserId == u.Id),
                TotalSpent = _context.Payments
                    .Where(p => p.Reservation.UserId == u.Id && p.Status == Domain.Enums.PaymentStatus.Completed)
                    .Sum(p => (decimal?)p.Amount) ?? 0
            })
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        return Ok(users);
    }

    // GET: api/Users/5
    [HttpGet("{id}")]
    public async Task<ActionResult> GetUser(int id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound(new { message = "Utilisateur non trouvé" });

        var reservations = await _context.Reservations
            .Where(r => r.UserId == id)
            .Include(r => r.Event)
            .Include(r => r.Payment)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new
            {
                r.Id,
                r.ReservationCode,
                EventName = r.Event.Name,
                r.TotalAmount,
                r.Status,
                r.CreatedAt,
                PaymentStatus = r.Payment != null ? r.Payment.Status : (Domain.Enums.PaymentStatus?)null
            })
            .ToListAsync();

        var userInfo = new
        {
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email,
            user.Role,
            user.CreatedAt,
            ReservationCount = reservations.Count,
            TotalSpent = await _context.Payments
                .Where(p => p.Reservation.UserId == id && p.Status == Domain.Enums.PaymentStatus.Completed)
                .SumAsync(p => (decimal?)p.Amount) ?? 0,
            Reservations = reservations
        };

        return Ok(userInfo);
    }

    // PUT: api/Users/5/role
    [HttpPut("{id}/role")]
    public async Task<ActionResult> UpdateUserRole(int id, [FromBody] UpdateRoleRequest request)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound(new { message = "Utilisateur non trouvé" });

        // Empêcher de modifier son propre rôle
        var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        if (currentUserId == id)
            return BadRequest(new { message = "Vous ne pouvez pas modifier votre propre rôle" });

        user.Role = request.Role;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Rôle mis à jour avec succès", role = user.Role });
    }

    // GET: api/Users/stats
    [HttpGet("stats")]
    public async Task<ActionResult> GetUserStats()
    {
        var totalUsers = await _context.Users.CountAsync();
        var clientCount = await _context.Users.CountAsync(u => u.Role == Domain.Enums.UserRole.Client);
        var organizerCount = await _context.Users.CountAsync(u => u.Role == Domain.Enums.UserRole.Organisateur);
        var adminCount = await _context.Users.CountAsync(u => u.Role == Domain.Enums.UserRole.Admin);

        var newUsersThisMonth = await _context.Users
            .CountAsync(u => u.CreatedAt >= DateTime.UtcNow.AddMonths(-1));

        return Ok(new
        {
            TotalUsers = totalUsers,
            Clients = clientCount,
            Organizers = organizerCount,
            Admins = adminCount,
            NewThisMonth = newUsersThisMonth
        });
    }

    // DELETE: api/Users/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound(new { message = "Utilisateur non trouvé" });

        // Empêcher la suppression de son propre compte
        var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        if (currentUserId == id)
            return BadRequest(new { message = "Vous ne pouvez pas supprimer votre propre compte" });

        // Vérifier si l'utilisateur a des réservations
        var hasReservations = await _context.Reservations.AnyAsync(r => r.UserId == id);

        if (hasReservations)
            return BadRequest(new { message = "Impossible de supprimer un utilisateur avec des réservations" });

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Utilisateur supprimé avec succès" });
    }
}

// Classe pour la requête de modification de rôle
public class UpdateRoleRequest
{
    public Domain.Enums.UserRole Role { get; set; }
}