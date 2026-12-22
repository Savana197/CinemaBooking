using System;
using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Data.Configuration;

public class SeatTypeConfiguration : IEntityTypeConfiguration<SeatType>
{
    public void Configure(EntityTypeBuilder<SeatType> b)
    {
        b.Property(x => x.Code).HasMaxLength(20).IsRequired();
        b.Property(x => x.Name).HasMaxLength(50).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();

        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_SeatType_Surcharge", "[Surcharge] >= 0");
            t.HasCheckConstraint("CK_SeatType_Width", "[Width] IN (4, 5, 8)");
        });

        b.HasData(
            new SeatType { Id = 1, Code = "STANDARD",   Name = "Standard",          Surcharge = 0m,   Width = 4 },
            new SeatType { Id = 2, Code = "VIP",        Name = "VIP",                 Surcharge = 200m, Width = 5 },
            new SeatType { Id = 3, Code = "LOVE",       Name = "Love seat (for two)", Surcharge = 300m, Width = 8 },
            new SeatType { Id = 4, Code = "WHEELCHAIR", Name = "Wheelchair accessible", Surcharge = 0m,  Width = 8 });
    }
}
