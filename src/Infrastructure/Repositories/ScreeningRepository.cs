using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.Repositories;

public class ScreeningRepository : IScreeningRepository
{
    private readonly AppDbContext _context;

    public ScreeningRepository(AppDbContext context)
    {
        _context = context;
    }
    public void AddScreening(Screening toAdd)
    {
        _context.Add(toAdd);
    }

    public Task<List<Screening>> GetAllScreenings(int? cinemaId, int? hallId, int? movieId, DateTime? fromUtc, DateTime? toUtc, bool includeCancelled, CancellationToken cancellationToken)
    {

        IQueryable<Screening> query = _context.Screenings.AsNoTracking();
        if (cinemaId != null) query = query.Where(s => s.Hall.CinemaId == cinemaId);
        if (hallId != null) query = query.Where(s => s.HallId == hallId);
        if (movieId != null) query = query.Where(s => s.MovieId == movieId);
        if (fromUtc != null) query = query.Where(s => s.StartsAtUtc >= fromUtc);
        if (toUtc != null) query = query.Where(s => s.StartsAtUtc < toUtc);
        if (!includeCancelled) query = query.Where(s => s.Status != ScreeningStatus.Cancelled);
        query = query.OrderBy(s => s.Status == ScreeningStatus.Scheduled ? 0 : 1).
        ThenBy(s => s.StartsAtUtc).
        ThenBy(s => s.Movie.Title).
        ThenBy(s => s.Hall.Cinema.Name).
        ThenBy(s => s.Hall.Name);

        return query.ToListAsync(cancellationToken);
    }

    public Task<Screening?> GetScreeningById(int id, CancellationToken cancellationToken)
    {
        return _context.Screenings.Where(s => s.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public Task<Screening?> GetScreeningWithSeats(int id, CancellationToken cancellationToken)
    {
        return _context.Screenings.
            AsNoTracking().
            Include(s => s.Movie).
            Include(s => s.Hall.Cinema).
            Include(s => s.ScreeningSeats).
                ThenInclude(ss => ss.Seat).
                    ThenInclude(st => st.SeatType).
            FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    }

    public Task<Screening?> GetScreeningWithSomeSeats(int id, List<int> seatIds, CancellationToken cancellationToken)
    {
        return _context.Screenings.
            Include(s => s.ScreeningSeats.Where(ss => seatIds.Contains(ss.SeatId))).
             ThenInclude(ss => ss.Seat).
                ThenInclude(seat => seat.SeatType).FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public Task<bool> HasOverlap(int hallId, DateTime startsAtUtc, DateTime endsAtUtc, CancellationToken cancellationToken)
    {
        IQueryable<Screening> query = _context.Screenings.
        Where(s => s.HallId == hallId).
        Where(s => s.StartsAtUtc < endsAtUtc && s.EndsAtUtc > startsAtUtc).
        Where(s => s.Status == ScreeningStatus.Scheduled);
        return query.AnyAsync(cancellationToken);
    }
}
