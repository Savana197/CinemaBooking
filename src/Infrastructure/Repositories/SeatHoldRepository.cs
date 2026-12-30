using System;
using CinemaBooking.Application.DTO;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.Repositories;

public class SeatHoldRepository : ISeatHoldRepository
{
    private readonly AppDbContext _context;

    public SeatHoldRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<SeatHold?> GetActiveHold(Guid userId, int ScreeningId, CancellationToken cancellationToken)
    {
        return await _context.SeatHolds.FirstOrDefaultAsync(sh => sh.UserId == userId && sh.ScreeningId == ScreeningId && sh.Status == SeatHoldStatus.Active, cancellationToken);
    }

    public async Task<SeatHold?> GetHoldById(Guid id, CancellationToken cancellationToken)
    {
        return await _context.SeatHolds.Include(sh => sh.ScreeningSeats).FirstOrDefaultAsync(sh => sh.Id == id, cancellationToken);
    }

    public async Task<SeatHold?> GetHoldByIdWithDetails(Guid id, CancellationToken cancellationToken)
    {
        return await _context.SeatHolds.
            Include(sh => sh.Screening).
                ThenInclude(s => s.Movie)
            .Include(sh => sh.Screening)
                .ThenInclude(s => s.Hall).
            Include(sh => sh.ScreeningSeats).
                ThenInclude(ss => ss.Seat).
                    ThenInclude(s => s.SeatType).
            FirstOrDefaultAsync(sh => sh.Id == id, cancellationToken);
    }
}
