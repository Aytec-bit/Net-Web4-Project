using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MisterTicket.Domain.Entities;

namespace MisterTicket.Infrastructure.Data.Configurations;

public class ReservationSeatConfiguration : IEntityTypeConfiguration<ReservationSeat>
{
    public void Configure(EntityTypeBuilder<ReservationSeat> builder)
    {
        builder.HasKey(rs => rs.Id);

        builder.Property(rs => rs.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        // Index pour éviter les doublons
        builder.HasIndex(rs => new { rs.ReservationId, rs.SeatId })
            .IsUnique();

        // Relations
        builder.HasOne(rs => rs.Reservation)
            .WithMany(r => r.ReservationSeats)
            .HasForeignKey(rs => rs.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rs => rs.Seat)
            .WithMany(s => s.ReservationSeats)
            .HasForeignKey(rs => rs.SeatId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
