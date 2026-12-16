using System;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Data.Configuration;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> b)
    {
        b.HasOne<AppUser>().WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Screening).WithMany()
            .HasForeignKey(x => x.ScreeningId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.SeatHold).WithMany()
            .HasForeignKey(x => x.SeatHoldId).OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.SeatHoldId).IsUnique().HasFilter("[SeatHoldId] IS NOT NULL");
        b.HasIndex(x => new { x.UserId, x.CreatedAtUtc });

        b.ToTable(t => t.HasCheckConstraint("CK_Booking_Total", "[TotalPrice] >= 0"));
    }
}
