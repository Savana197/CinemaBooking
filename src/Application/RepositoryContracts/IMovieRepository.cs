using System;
using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.RepositoryContracts;

public interface IMovieRepository
{
    void AddMovie(Movie movie);
    Task<Movie?> GetMovieById(int id, CancellationToken cancellationToken);
    Task<List<Movie>> GetAllMovies(string? title, bool includeInactives, CancellationToken cancellationToken);
    Task<bool> MovieExists(string title, DateOnly? releaseDate, int? excludeId, CancellationToken cancellationToken);

}
