using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.DTO;

public record SeatTypeUpdateRequest(string Name, decimal Surcharge);

public record SeatTypeResponse(int Id, string Code, string Name, decimal Surcharge, int Width);

public static class SeatTypeResponseExtensions
{
    public static SeatTypeResponse ToSeatTypeResponse(this SeatType seatType) => new(
        seatType.Id,
        seatType.Code,
        seatType.Name,
        seatType.Surcharge,
        seatType.Width);
}
