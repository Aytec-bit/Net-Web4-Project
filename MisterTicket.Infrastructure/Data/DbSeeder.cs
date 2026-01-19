using MisterTicket.Domain.Entities;
using MisterTicket.Domain.Enums;

namespace MisterTicket.Infrastructure.Data;

public static class DbSeeder
{
    public static void SeedDatabase(ApplicationDbContext context)
    {
        // Vérifier si des données existent déjà
        if (context.Users.Any())
            return;

        // Créer des utilisateurs de test
        var admin = new User
        {
            FirstName = "Admin",
            LastName = "System",
            Email = "admin@misterticket.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var organizer = new User
        {
            FirstName = "Jean",
            LastName = "Dupont",
            Email = "organizer@misterticket.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Organizer123!"),
            Role = UserRole.Organisateur,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var client = new User
        {
            FirstName = "Marie",
            LastName = "Martin",
            Email = "client@misterticket.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Client123!"),
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        context.Users.AddRange(admin, organizer, client);
        context.SaveChanges();

        // Créer un stade
        var stadium = new Stadium
        {
            Name = "Stade Olympique",
            Address = "123 Rue du Sport",
            City = "Paris",
            Country = "France",
            Capacity = 80000,
            Description = "Le plus grand stade de la capitale",
            CreatedAt = DateTime.UtcNow
        };

        context.Stadiums.Add(stadium);
        context.SaveChanges();

        // Créer des zones tarifaires
        var priceZones = new List<PriceZone>
        {
            new PriceZone
            {
                Name = "VIP",
                ColorCode = "#FFD700",
                BasePrice = 150.00m,
                Description = "Places VIP avec services premium",
                StadiumId = stadium.Id
            },
            new PriceZone
            {
                Name = "Tribune Centrale",
                ColorCode = "#FF6B6B",
                BasePrice = 80.00m,
                Description = "Vue centrale optimale",
                StadiumId = stadium.Id
            },
            new PriceZone
            {
                Name = "Tribune Latérale",
                ColorCode = "#4ECDC4",
                BasePrice = 50.00m,
                Description = "Vue latérale",
                StadiumId = stadium.Id
            },
            new PriceZone
            {
                Name = "Tribune Supérieure",
                ColorCode = "#95E1D3",
                BasePrice = 30.00m,
                Description = "Vue en hauteur",
                StadiumId = stadium.Id
            }
        };

        context.PriceZones.AddRange(priceZones);
        context.SaveChanges();

        // Créer des sièges (simplifié - 100 sièges par zone)
        var seats = new List<Seat>();
        var seatNumber = 1;

        for (int section = 1; section <= 4; section++)
        {
            var priceZone = priceZones[section - 1];

            for (int row = 1; row <= 10; row++)
            {
                for (int seat = 1; seat <= 10; seat++)
                {
                    seats.Add(new Seat
                    {
                        SeatNumber = $"{seat}",
                        Row = $"{row}",
                        Section = section,
                        Status = SeatStatus.Available,
                        StadiumId = stadium.Id,
                        PriceZoneId = priceZone.Id,
                        PositionX = seat * 30,
                        PositionY = row * 30
                    });
                }
            }
        }

        context.Seats.AddRange(seats);
        context.SaveChanges();

        // Créer des événements
        var events = new List<Event>
        {
            new Event
            {
                Name = "Concert de Rock Legends",
                Description = "Une soirée inoubliable avec les plus grandes légendes du rock",
                EventDate = DateTime.UtcNow.AddDays(30),
                DoorsOpenTime = DateTime.UtcNow.AddDays(30).AddHours(-1),
                Category = "Concert",
                ImageUrl = "/images/rock-concert.jpg",
                StadiumId = stadium.Id,
                OrganizerId = organizer.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Event
            {
                Name = "Match de Football - Finale",
                Description = "La grande finale du championnat national",
                EventDate = DateTime.UtcNow.AddDays(45),
                DoorsOpenTime = DateTime.UtcNow.AddDays(45).AddHours(-2),
                Category = "Sport",
                ImageUrl = "/images/football-match.jpg",
                StadiumId = stadium.Id,
                OrganizerId = organizer.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Event
            {
                Name = "Festival de Musique Électronique",
                Description = "3 jours de musique électronique avec les meilleurs DJs du monde",
                EventDate = DateTime.UtcNow.AddDays(60),
                DoorsOpenTime = DateTime.UtcNow.AddDays(60).AddHours(-3),
                Category = "Festival",
                ImageUrl = "/images/edm-festival.jpg",
                StadiumId = stadium.Id,
                OrganizerId = organizer.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Events.AddRange(events);
        context.SaveChanges();
    }
}
