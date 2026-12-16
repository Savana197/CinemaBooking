using System;
using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Data.Configuration;

public class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> b)
    {
        b.Property(x => x.RowLabel).HasMaxLength(3).IsRequired();

        // Two seats can't have the same logical name
        b.HasIndex(x => new { x.HallId, x.RowLabel, x.Number }).IsUnique();
        // Two seats can't have the same place in seat grid
        b.HasIndex(x => new { x.HallId, x.GridRow, x.GridColumn }).IsUnique();

        b.HasOne(x => x.Hall).WithMany(h => h.Seats)
            .HasForeignKey(x => x.HallId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.SeatType).WithMany(t => t.Seats)
            .HasForeignKey(x => x.SeatTypeId).OnDelete(DeleteBehavior.Restrict);

        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Seat_Number", "[Number] > 0");
            t.HasCheckConstraint("CK_Seat_Grid", "[GridRow] >= 0 AND [GridColumn] >= 0");
        });
    }
}
