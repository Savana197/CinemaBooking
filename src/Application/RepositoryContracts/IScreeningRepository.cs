using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.RepositoryContracts;

public interface IScreeningRepository
{
    void AddScreening(Screening toAdd);
    public Task<List<Screening>> GetAllScreenings(int? cinemaId, int? hallId, int? movieId, DateTime? fromUtc, DateTime? toUtc, bool includeCancelled, CancellationToken cancellationToken);
    Task<bool> HasOverlap(int hallId, DateTime startsAtUtc, DateTime endsAtUtc, CancellationToken cancellationToken);
    Task<Screening?> GetScreeningById(int id, CancellationToken cancellationToken);
    Task<Screening?> GetScreeningWithSeats(int id, CancellationToken cancellationToken);
    Task<Screening?> GetScreeningWithSomeSeats(int id, List<int> seatIds, CancellationToken cancellationToken);
}
