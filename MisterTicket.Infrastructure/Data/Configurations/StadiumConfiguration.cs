using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MisterTicket.Domain.Entities;

namespace MisterTicket.Infrastructure.Data.Configurations;

public class StadiumConfiguration : IEntityTypeConfiguration<Stadium>
{
    public void Configure(EntityTypeBuilder<Stadium> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.Address)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(s => s.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Country)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Capacity)
            .IsRequired();

        builder.Property(s => s.Description)
            .HasMaxLength(1000);

        builder.Property(s => s.ImageUrl)
            .HasMaxLength(500);

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        // Relations
        builder.HasMany(s => s.Events)
            .WithOne(e => e.Stadium)
            .HasForeignKey(e => e.StadiumId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.PriceZones)
            .WithOne(pz => pz.Stadium)
            .HasForeignKey(pz => pz.StadiumId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.Seats)
            .WithOne(seat => seat.Stadium)
            .HasForeignKey(seat => seat.StadiumId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
