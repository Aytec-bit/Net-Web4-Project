namespace MisterTicket.Domain.Enums;

public enum ReservationStatus
{
    Pending = 0,      // En cours
    Paid = 1,         // Payée
    Cancelled = 2,    // Annulée
    Expired = 3       // Expirée (temps limite dépassé)
}
