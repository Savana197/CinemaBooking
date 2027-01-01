using System;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Application.ServiceContracts;

public interface IBookingService
{
    Task<BookingResponse> CreateBooking(BookingAddRequest request, CancellationToken cancellationToken);
    Task<BookingResponse> GetBookingById(Guid id, CancellationToken cancellationToken);
    Task<List<BookingResponse>> GetBookings(CancellationToken cancellationToken);
}
