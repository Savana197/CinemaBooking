using System;
using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.DTO;

public record BookingAddRequest(Guid HoldId);
public record BookingResponse(Guid Id, string MovieName, string HallName, DateTime StartsAtUtc, decimal TotalPrice, List<TicketResponse> Tickets);
public record TicketResponse(Guid Id, string RowLabel, int Number, string SeatTypeCode, decimal Price, string QrToken);
public static class BookingExtensions
{
    public static BookingResponse ToBookingResponse(this Booking booking) => new(
        Id: booking.Id,
        MovieName: booking.Screening.Movie.Title,
        HallName: booking.Screening.Hall.Name,
        StartsAtUtc: booking.Screening.StartsAtUtc,
        TotalPrice: booking.TotalPrice,
        Tickets: booking.Tickets.Select(t => new TicketResponse(
            Id: t.Id,
            RowLabel: t.ScreeningSeat.Seat.RowLabel,
            Number: t.ScreeningSeat.Seat.Number,
            SeatTypeCode: t.ScreeningSeat.Seat.SeatType.Code,
            Price: t.Price,
            QrToken: t.QrToken)).ToList());
}