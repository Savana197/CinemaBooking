using System;
using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Data.Configuration;

public class HallConfiguration : IEntityTypeConfiguration<Hall>
{
    public void Configure(EntityTypeBuilder<Hall> b)
    {
        b.Property(x => x.Name).HasMaxLength(50).IsRequired();
        b.HasIndex(x => new { x.CinemaId, x.Name }).IsUnique();
        // Restricted: cinema is deactivated (IsActive), not deleted,
        // so halls, screenings and tickets keep their history
        b.HasOne(x => x.Cinema).WithMany(c => c.Halls)
            .HasForeignKey(x => x.CinemaId).OnDelete(DeleteBehavior.Restrict);

        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Hall_GridRows", "[GridRows] BETWEEN 1 AND 50");
            t.HasCheckConstraint("CK_Hall_GridColumns", "[GridColumns] BETWEEN 4 AND 200");
        });
    }
}

