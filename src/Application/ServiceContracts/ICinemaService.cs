using System;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Application.ServiceContracts;

public interface ICinemaService
{
Task<CinemaResponse> AddCinema(CinemaAddRequest request, CancellationToken cancellationToken = default);
Task<CinemaResponse> GetCinemaById(int id, CancellationToken cancellationToken = default);
Task<List<CinemaResponse>> GetAllCinemas(string? city, bool includeInactive, CancellationToken cancellationToken = default);
Task<CinemaResponse> UpdateCinema(int id, CinemaUpdateRequest request, CancellationToken cancellationToken = default);
Task ActivateCinema(int id, CancellationToken cancellationToken = default);
Task DeactivateCinema(int id, CancellationToken cancellationToken = default);
}
