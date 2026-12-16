using System;
using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Data.Configuration;

public class ScreeningConfiguration : IEntityTypeConfiguration<Screening>
{
    public void Configure(EntityTypeBuilder<Screening> b)
    {
        //for optimistic concurrency
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasOne(x => x.Movie).WithMany(m => m.Screenings)
            .HasForeignKey(x => x.MovieId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Hall).WithMany(h => h.Screenings)
            .HasForeignKey(x => x.HallId).OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HallId, x.StartsAtUtc })
            .IncludeProperties(x => new { x.EndsAtUtc, x.Status });

        // For what is shown today 
        b.HasIndex(x => new { x.StartsAtUtc, x.MovieId });

        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Screening_Times", "[EndsAtUtc] > [StartsAtUtc]");
            t.HasCheckConstraint("CK_Screening_Price", "[BasePrice] >= 0");
        });
    }
}
