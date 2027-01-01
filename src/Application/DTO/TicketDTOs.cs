using System;

namespace CinemaBooking.Application.DTO;


    public record TicketCheckInRequest(string QrToken);
    public record TicketCheckInResponse(string MovieName, string HallName, DateTime StartsAtUtc, string RowLabel, int Number, string SeatTypeCode);

