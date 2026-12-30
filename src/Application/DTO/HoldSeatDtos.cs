using System;

namespace CinemaBooking.Application.DTO;

public record HoldAddRequest(int ScreeningId, List<int> SeatIds);
public record HeldSeatResponse(int SeatId, string RowLabel, int Number, string SeatTypeCode, decimal Price);
public record HoldResponse(Guid Id, int ScreeningId, DateTime ExpiresAtUtc, List<HeldSeatResponse> Seats, decimal TotalPrice);

