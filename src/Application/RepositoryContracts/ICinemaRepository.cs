using System;
using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.RepositoryContracts;

public interface ICinemaRepository
{
    void AddCinema(Cinema cinema);
    Task<Cinema?> GetCinemaById(int id, CancellationToken cancellationToken=default);
    Task<List<Cinema>> GetAllCinemas(string? city, bool includeInactive, CancellationToken cancellationToken=default);
    Task<bool> CinemaExists(string city, string name, int? excludeId, CancellationToken cancellationToken=default);

}
