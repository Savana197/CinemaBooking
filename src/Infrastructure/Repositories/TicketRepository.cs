using System;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Infrastructure.Data;
using CinemaBooking.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _context;

    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<bool> CheckIn(Ticket ticket, DateTime now, Guid userId, CancellationToken cancellationToken)
    {
        int rows = await _context.Tickets.
        Where(t => t.Id == ticket.Id && !t.IsCancelled && t.CheckedInAtUtc == null).
        ExecuteUpdateAsync(s =>
        {
            s.SetProperty(t => t.CheckedInAtUtc, now);
            s.SetProperty(t => t.CheckedInByUserId, userId);
        }, cancellationToken);
        if (rows == 1) return true;
        return false;
    }

    public Task<Ticket?> GetTicketByQrToken(string qrToken, CancellationToken cancellationToken)
    {
        return _context.Tickets.AsNoTracking().
            Include(t => t.ScreeningSeat.Seat.SeatType).
            Include(t => t.Booking.Screening.Movie).
            Include(t => t.Booking.Screening.Hall).
            FirstOrDefaultAsync(t => t.QrToken == qrToken, cancellationToken);
    }
}
