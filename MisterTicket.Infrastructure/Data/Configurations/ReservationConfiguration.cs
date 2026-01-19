using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MisterTicket.Domain.Entities;

namespace MisterTicket.Infrastructure.Data.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.ReservationCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(r => r.ReservationCode)
            .IsUnique();

        builder.Property(r => r.Status)
            .IsRequired();

        builder.Property(r => r.TotalAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.Property(r => r.ExpiresAt)
            .IsRequired();

        // Relations
        builder.HasOne(r => r.User)
            .WithMany(u => u.Reservations)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Event)
            .WithMany(e => e.Reservations)
            .HasForeignKey(r => r.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Payment)
            .WithOne(p => p.Reservation)
            .HasForeignKey<Reservation>(r => r.PaymentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.ReservationSeats)
            .WithOne(rs => rs.Reservation)
            .HasForeignKey(rs => rs.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.Tickets)
            .WithOne(t => t.Reservation)
            .HasForeignKey(t => t.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
