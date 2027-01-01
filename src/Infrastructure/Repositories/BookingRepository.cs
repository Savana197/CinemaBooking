using System;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _context;

    public BookingRepository(AppDbContext context)
    {
        _context = context;
    }
    public void AddBooking(Booking booking)
    {
        _context.Bookings.Add(booking);
    }

    public Task<Booking?> GetBookingById(Guid id, CancellationToken cancellationToken)
    {
        return _context.Bookings.AsNoTracking().
            Where(b => b.Id == id).
            Include(b => b.Screening.Movie).
            Include(b => b.Screening.Hall).
            Include(b => b.Tickets).
                ThenInclude(t => t.ScreeningSeat.Seat.SeatType).
            FirstOrDefaultAsync(cancellationToken);
    }

    public Task<List<Booking>> GetBookings(Guid userId, CancellationToken cancellationToken)
    {
        return _context.Bookings.AsNoTracking().
            Where(b => b.UserId == userId).
            OrderByDescending(b => b.CreatedAtUtc).
            Include(b => b.Screening.Movie).
            Include(b => b.Screening.Hall).
            Include(b => b.Tickets).
                ThenInclude(t => t.ScreeningSeat.Seat.SeatType).
            ToListAsync(cancellationToken);
    }
}
