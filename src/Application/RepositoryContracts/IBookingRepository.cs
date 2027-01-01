using System;
using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.RepositoryContracts;

public interface IBookingRepository
{
    void AddBooking(Booking booking);
    Task<Booking?> GetBookingById(Guid id, CancellationToken cancellationToken);
    Task<List<Booking>> GetBookings(Guid userId, CancellationToken cancellationToken);
}
