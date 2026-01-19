using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MisterTicket.Domain.Entities;

namespace MisterTicket.Infrastructure.Data.Configurations;

public class PriceZoneConfiguration : IEntityTypeConfiguration<PriceZone>
{
    public void Configure(EntityTypeBuilder<PriceZone> builder)
    {
        builder.HasKey(pz => pz.Id);

        builder.Property(pz => pz.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(pz => pz.ColorCode)
            .IsRequired()
            .HasMaxLength(7); // Format hex: #RRGGBB

        builder.Property(pz => pz.BasePrice)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(pz => pz.Description)
            .HasMaxLength(500);

        // Relations
        builder.HasOne(pz => pz.Stadium)
            .WithMany(s => s.PriceZones)
            .HasForeignKey(pz => pz.StadiumId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(pz => pz.Seats)
            .WithOne(seat => seat.PriceZone)
            .HasForeignKey(seat => seat.PriceZoneId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
