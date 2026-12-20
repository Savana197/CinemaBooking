using System;
using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.DTO;

public record MovieAddRequest(string Title, string? Description, 
    int DurationMinutes, string? AgeRating, 
    DateOnly? ReleaseDate, string? PosterUrl)
{
    public Movie ToMovie()
    {
        return new Movie
        {
            Title = Title.Trim(),
            Description = Description?.Trim(),
            DurationMinutes = DurationMinutes,
            AgeRating = AgeRating?.Trim(),
            ReleaseDate = ReleaseDate,
            PosterUrl = PosterUrl?.Trim()
        };
    }
}
public record MovieUpdateRequest(string Title, string? Description, 
    int DurationMinutes, string? AgeRating, 
    DateOnly? ReleaseDate, string? PosterUrl){}
public record MovieResponse(int Id, string Title, 
    string? Description, int DurationMinutes, string? AgeRating, 
    DateOnly? ReleaseDate, string? PosterUrl, bool IsActive);

public static class MovieResponseExtensions
{
    public static MovieResponse ToMovieResponse(this Movie movie) => new(
        movie.Id,
        movie.Title,
        movie.Description,
        movie.DurationMinutes,
        movie.AgeRating,
        movie.ReleaseDate,
        movie.PosterUrl,
        movie.IsActive);
}
