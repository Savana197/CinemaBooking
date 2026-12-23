using System;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Application.ServiceContracts;

public interface IScreeningService
{
    Task<ScreeningResponse> AddScreening(ScreeningAddRequest request, CancellationToken cancellationToken);
    Task<ScreeningResponse> GetScreeningById(int id, CancellationToken cancellationToken);
    Task<List<ScreeningResponse>> GetAllScreenings(int? cinemaId, int? hallId, int? movieId, DateTime? fromUtc, DateTime? toUtc, bool includeCancelled, CancellationToken cancellationToken);
    Task CancelScreening(int id, CancellationToken cancellationToken);
    Task<ScreeningSeatsResponse> GetScreeningSeats(int id, CancellationToken cancellationToken);
}
