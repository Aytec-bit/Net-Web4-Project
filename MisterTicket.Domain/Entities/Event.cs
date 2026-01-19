namespace MisterTicket.Domain.Entities;

public class Event
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public DateTime? DoorsOpenTime { get; set; }
    public string Category { get; set; } = string.Empty; // "Sport", "Concert", "Théâtre", etc.
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Foreign keys
    public int StadiumId { get; set; }
    public int OrganizerId { get; set; }

    // Navigation properties
    public Stadium Stadium { get; set; } = null!;
    public User Organizer { get; set; } = null!;
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
