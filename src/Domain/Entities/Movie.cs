using System;

namespace CinemaBooking.Domain.Entities;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public string? AgeRating { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public string? PosterUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Screening> Screenings { get; set; } = new List<Screening>();
}