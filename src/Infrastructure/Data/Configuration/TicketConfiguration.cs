using System;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Data.Configuration;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> b)
    {
        b.Property(x => x.QrToken).HasMaxLength(64).IsRequired();
        b.HasIndex(x => x.QrToken).IsUnique();

        b.HasIndex(x => x.ScreeningSeatId).IsUnique().HasFilter("[IsCancelled] = 0");

        b.HasOne(x => x.Booking).WithMany(bk => bk.Tickets)
            .HasForeignKey(x => x.BookingId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ScreeningSeat).WithMany()
            .HasForeignKey(x => x.ScreeningSeatId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<AppUser>().WithMany()
            .HasForeignKey(x => x.CheckedInByUserId).OnDelete(DeleteBehavior.Restrict);

        b.ToTable(t => t.HasCheckConstraint("CK_Ticket_Price", "[Price] >= 0"));
    }
}
