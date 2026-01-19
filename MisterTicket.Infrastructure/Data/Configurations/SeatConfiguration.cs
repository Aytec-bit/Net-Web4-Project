using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MisterTicket.Domain.Entities;

namespace MisterTicket.Infrastructure.Data.Configurations;

public class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.SeatNumber)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(s => s.Row)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(s => s.Section)
            .IsRequired();

        builder.Property(s => s.Status)
            .IsRequired();

        // Index composé pour unicité des sièges par stade
        builder.HasIndex(s => new { s.StadiumId, s.Section, s.Row, s.SeatNumber })
            .IsUnique();

        // Relations
        builder.HasOne(s => s.Stadium)
            .WithMany(st => st.Seats)
            .HasForeignKey(s => s.StadiumId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.PriceZone)
            .WithMany(pz => pz.Seats)
            .HasForeignKey(s => s.PriceZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.ReservationSeats)
            .WithOne(rs => rs.Seat)
            .HasForeignKey(rs => rs.SeatId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
