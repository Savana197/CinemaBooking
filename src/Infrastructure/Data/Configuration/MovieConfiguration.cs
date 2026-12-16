using System;
using CinemaBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.Data.Configuration;

public class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> b)
    {
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.Description).HasMaxLength(2000);
        b.Property(x => x.AgeRating).HasMaxLength(10);
        b.Property(x => x.PosterUrl).HasMaxLength(500);
        b.HasIndex(x => x.Title);

        b.ToTable(t => t.HasCheckConstraint("CK_Movie_Duration", "[DurationMinutes] BETWEEN 1 AND 600"));
    }
}
