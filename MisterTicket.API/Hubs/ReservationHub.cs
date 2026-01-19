using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using MisterTicket.Application.DTOs.Seat;

namespace MisterTicket.API.Hubs;

[Authorize]
public class ReservationHub : Hub
{
    private static readonly Dictionary<int, HashSet<string>> EventConnections = new();

    public async Task JoinEventGroup(int eventId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Event-{eventId}");

        lock (EventConnections)
        {
            if (!EventConnections.ContainsKey(eventId))
                EventConnections[eventId] = new HashSet<string>();

            EventConnections[eventId].Add(Context.ConnectionId);
        }

        await Clients.Group($"Event-{eventId}").SendAsync("UserJoined", Context.ConnectionId);
    }

    public async Task LeaveEventGroup(int eventId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Event-{eventId}");

        lock (EventConnections)
        {
            if (EventConnections.ContainsKey(eventId))
            {
                EventConnections[eventId].Remove(Context.ConnectionId);

                if (EventConnections[eventId].Count == 0)
                    EventConnections.Remove(eventId);
            }
        }

        await Clients.Group($"Event-{eventId}").SendAsync("UserLeft", Context.ConnectionId);
    }

    public async Task NotifySeatStatusChanged(int eventId, SeatDto seat)
    {
        await Clients.Group($"Event-{eventId}").SendAsync("SeatStatusChanged", seat);
    }

    public async Task NotifyReservationCreated(int eventId, object reservation)
    {
        await Clients.Group($"Event-{eventId}").SendAsync("ReservationCreated", reservation);
    }

    public async Task NotifyReservationCancelled(int eventId, int reservationId, List<int> releasedSeatIds)
    {
        await Clients.Group($"Event-{eventId}").SendAsync("ReservationCancelled", new
        {
            reservationId,
            releasedSeatIds
        });
    }

    public async Task NotifyPaymentCompleted(int eventId, int reservationId)
    {
        await Clients.Group($"Event-{eventId}").SendAsync("PaymentCompleted", reservationId);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        // Nettoyer les connexions
        lock (EventConnections)
        {
            foreach (var kvp in EventConnections.ToList())
            {
                kvp.Value.Remove(Context.ConnectionId);

                if (kvp.Value.Count == 0)
                    EventConnections.Remove(kvp.Key);
            }
        }

        await base.OnDisconnectedAsync(exception);
    }
}
