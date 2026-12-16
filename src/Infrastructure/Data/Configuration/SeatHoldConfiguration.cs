using System;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Data.Configuration;

public class SeatHoldConfiguration : IEntityTypeConfiguration<SeatHold>
{
    public void Configure(EntityTypeBuilder<SeatHold> b)
    {
        b.HasOne(x => x.Screening).WithMany()
            .HasForeignKey(x => x.ScreeningId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<AppUser>().WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.UserId, x.ScreeningId }).IsUnique().HasFilter("[Status] = 'Active'");

        b.HasIndex(x => x.ExpiresAtUtc).HasFilter("[Status] = 'Active'");

        b.ToTable(t => t.HasCheckConstraint("CK_SeatHold_Times", "[ExpiresAtUtc] > [CreatedAtUtc]"));
    }
}
