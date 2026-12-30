using System;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Application.ServiceContracts;

public interface IBookingService
{
    Task<BookingResponse> CreateBooking(BookingAddRequest request, CancellationToken cancellationToken);
}
