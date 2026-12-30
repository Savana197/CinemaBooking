using System;

namespace CinemaBooking.Application.DTO;

public record BookingAddRequest(Guid HoldId);
public record BookingResponse(Guid Id, string MovieName, string HallName, DateTime StartsAtUtc, decimal TotalPrice, List<TicketResponse> Tickets);
public record TicketResponse(Guid Id, string RowLabel, int Number, string SeatTypeCode, decimal Price, string QrToken);
