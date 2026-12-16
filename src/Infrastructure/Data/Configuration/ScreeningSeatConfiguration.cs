using System;
using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Data.Configuration;

public class ScreeningSeatConfiguration : IEntityTypeConfiguration<ScreeningSeat>
{
    public void Configure(EntityTypeBuilder<ScreeningSeat> b)
    {
        //for optimistic concurrency
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => new { x.ScreeningId, x.SeatId }).IsUnique();

        b.HasIndex(x => x.HeldUntilUtc).HasFilter("[Status] = 'Held'");

        b.HasOne(x => x.Screening).WithMany(s => s.ScreeningSeats)
            .HasForeignKey(x => x.ScreeningId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Seat).WithMany()
            .HasForeignKey(x => x.SeatId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.SeatHold).WithMany(h => h.ScreeningSeats)
            .HasForeignKey(x => x.SeatHoldId).OnDelete(DeleteBehavior.Restrict);

        //SeatHoldId and HeldUntilUtc properties must be consistent with value of Status property
        b.ToTable(t => t.HasCheckConstraint("CK_ScreeningSeat_HoldConsistency",
            "([Status] = 'Held' AND [SeatHoldId] IS NOT NULL AND [HeldUntilUtc] IS NOT NULL) OR " +
            "([Status] <> 'Held' AND [SeatHoldId] IS NULL AND [HeldUntilUtc] IS NULL)"));
    }
}
