namespace MisterTicket.Domain.Enums;

public enum SeatStatus
{
    Available = 0,          // Libre
    TemporaryReserved = 1,  // Réservé temporairement (blocage X minutes)
    Reserved = 2,           // Réservé et payé
    Blocked = 3             // Bloqué par l'organisateur
}
