namespace MisterTicket.Domain.Entities;

public class PriceZone
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Ex: "VIP", "Tribune Nord", "Catégorie 1"
    public string ColorCode { get; set; } = string.Empty; // Couleur hex pour la carte interactive
    public decimal BasePrice { get; set; }
    public string? Description { get; set; }

    // Foreign keys
    public int StadiumId { get; set; }

    // Navigation properties
    public Stadium Stadium { get; set; } = null!;
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
}
