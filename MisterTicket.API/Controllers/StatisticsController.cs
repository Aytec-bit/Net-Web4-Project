using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MisterTicket.Infrastructure.Data;

namespace MisterTicket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class StatisticsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<StatisticsController> _logger;

    public StatisticsController(ApplicationDbContext context, ILogger<StatisticsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult> GetDashboardStats()
    {
        try
        {
            _logger.LogInformation("Récupération des statistiques dashboard");

            // Statistiques simples
            var totalUsers = await _context.Users.CountAsync();
            var totalStadiums = await _context.Stadiums.CountAsync();
            var totalEvents = await _context.Events.CountAsync();
            var activeEvents = await _context.Events.CountAsync(e => e.IsActive);
            var totalReservations = await _context.Reservations.CountAsync();
            var paidReservations = await _context.Reservations.CountAsync(r => r.Status == Domain.Enums.ReservationStatus.Paid);
            var pendingReservations = await _context.Reservations.CountAsync(r => r.Status == Domain.Enums.ReservationStatus.Pending);

            // Revenus totaux
            var totalRevenue = await _context.Payments
                .Where(p => p.Status == Domain.Enums.PaymentStatus.Completed)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            // Billets
            var totalTickets = await _context.Tickets.CountAsync();
            var usedTickets = await _context.Tickets.CountAsync(t => t.IsUsed);

            // Utilisateurs par rôle
            var usersByRole = await _context.Users
                .GroupBy(u => u.Role)
                .Select(g => new { Role = g.Key.ToString(), Count = g.Count() })
                .ToListAsync();

            // Top 5 événements - simplifié
            var allEvents = await _context.Events
                .Include(e => e.Reservations)
                .OrderByDescending(e => e.Reservations.Count)
                .Take(5)
                .ToListAsync();

            var topEvents = allEvents.Select(e => new
            {
                e.Id,
                e.Name,
                e.EventDate,
                ReservationCount = e.Reservations.Count,
                Revenue = _context.Payments
                    .Where(p => p.Reservation.EventId == e.Id && p.Status == Domain.Enums.PaymentStatus.Completed)
                    .Sum(p => (decimal?)p.Amount) ?? 0
            }).ToList();

            // Réservations par mois - simplifié
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            var reservations = await _context.Reservations
                .Where(r => r.CreatedAt >= sixMonthsAgo)
                .ToListAsync();

            var reservationsByMonth = reservations
                .GroupBy(r => new { r.CreatedAt.Year, r.CreatedAt.Month })
                .Select(g => new
                {
                    Month = $"{g.Key.Year}-{g.Key.Month:D2}",
                    Count = g.Count(),
                    Revenue = g.Where(r => r.Status == Domain.Enums.ReservationStatus.Paid)
                        .Sum(r => r.TotalAmount)
                })
                .OrderBy(x => x.Month)
                .ToList();

            var stats = new
            {
                TotalUsers = totalUsers,
                TotalStadiums = totalStadiums,
                TotalEvents = totalEvents,
                ActiveEvents = activeEvents,
                TotalReservations = totalReservations,
                ConfirmedReservations = paidReservations,
                PendingReservations = pendingReservations,
                TotalRevenue = totalRevenue,
                TotalTickets = totalTickets,
                UsedTickets = usedTickets,
                UsersByRole = usersByRole,
                TopEvents = topEvents,
                ReservationsByMonth = reservationsByMonth
            };

            _logger.LogInformation("Statistiques récupérées avec succès");
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des statistiques");
            return StatusCode(500, new { message = "Erreur lors de la récupération des statistiques", error = ex.Message });
        }
    }

    [HttpGet("events/{eventId}")]
    public async Task<ActionResult> GetEventStats(int eventId)
    {
        try
        {
            var eventExists = await _context.Events.AnyAsync(e => e.Id == eventId);
            if (!eventExists)
                return NotFound(new { message = "Événement non trouvé" });

            var totalReservations = await _context.Reservations.CountAsync(r => r.EventId == eventId);
            var paidReservations = await _context.Reservations.CountAsync(r => r.EventId == eventId && r.Status == Domain.Enums.ReservationStatus.Paid);

            var totalSeatsReserved = await _context.ReservationSeats
                .CountAsync(rs => rs.Reservation.EventId == eventId);

            var totalRevenue = await _context.Payments
                .Where(p => p.Reservation.EventId == eventId && p.Status == Domain.Enums.PaymentStatus.Completed)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            // Réservations par zone
            var reservationsByZone = await _context.ReservationSeats
                .Where(rs => rs.Reservation.EventId == eventId)
                .Include(rs => rs.Seat)
                    .ThenInclude(s => s.PriceZone)
                .GroupBy(rs => rs.Seat.PriceZone.Name)
                .Select(g => new
                {
                    Zone = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            var stats = new
            {
                TotalReservations = totalReservations,
                PaidReservations = paidReservations,
                TotalSeatsReserved = totalSeatsReserved,
                TotalRevenue = totalRevenue,
                ReservationsByZone = reservationsByZone
            };

            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des statistiques de l'événement {EventId}", eventId);
            return StatusCode(500, new { message = "Erreur lors de la récupération des statistiques", error = ex.Message });
        }
    }

    [HttpGet("revenue")]
    public async Task<ActionResult> GetRevenueStats()
    {
        try
        {
            var totalRevenue = await _context.Payments
                .Where(p => p.Status == Domain.Enums.PaymentStatus.Completed)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            var payments = await _context.Payments
                .Where(p => p.Status == Domain.Enums.PaymentStatus.Completed && p.CompletedAt != null)
                .ToListAsync();

            var revenueByMonth = payments
                .GroupBy(p => new { p.CompletedAt!.Value.Year, p.CompletedAt.Value.Month })
                .Select(g => new
                {
                    Month = $"{g.Key.Year}-{g.Key.Month:D2}",
                    Amount = g.Sum(p => p.Amount)
                })
                .OrderBy(x => x.Month)
                .ToList();

            var revenueByPaymentMethod = payments
                .GroupBy(p => p.PaymentMethod)
                .Select(g => new
                {
                    Method = g.Key.ToString(),
                    Amount = g.Sum(p => p.Amount)
                })
                .ToList();

            var stats = new
            {
                TotalRevenue = totalRevenue,
                RevenueByMonth = revenueByMonth,
                RevenueByPaymentMethod = revenueByPaymentMethod
            };

            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des statistiques de revenus");
            return StatusCode(500, new { message = "Erreur lors de la récupération des statistiques", error = ex.Message });
        }
    }
}