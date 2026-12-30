using System;
using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.RepositoryContracts;

public interface IBookingRepository
{
    void AddBooking(Booking booking);
}
