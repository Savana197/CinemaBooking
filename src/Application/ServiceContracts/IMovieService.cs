using System;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Application.ServiceContracts;

public interface IMovieService
{
    Task<MovieResponse> AddMovie(MovieAddRequest request, CancellationToken cancellationToken = default);
    Task<MovieResponse> GetMovieById(int id, CancellationToken cancellationToken = default);
    Task<List<MovieResponse>> GetAllMovies(string? title, bool includeInactive, CancellationToken cancellationToken = default);
    Task<MovieResponse> UpdateMovie(int id, MovieUpdateRequest request, CancellationToken cancellationToken = default);
    Task ActivateMovie(int id, CancellationToken cancellationToken = default);
    Task DeactivateMovie(int id, CancellationToken cancellationToken = default);
}
