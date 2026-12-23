using System;
using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.DTO;

public record ScreeningAddRequest(int MovieId, int HallId, DateTime StartsAtUtc,
decimal BasePrice)
{
    public Screening ToScreening() => new()
    {
        MovieId = MovieId,
        HallId = HallId,
        StartsAtUtc = StartsAtUtc,
        BasePrice = BasePrice
    };
}

public record ScreeningResponse(int Id, int MovieId, int HallId, DateTime StartsAtUtc,
DateTime EndsAtUtc, decimal BasePrice, string ScreeningStatus);

public record ScreeningSeatsResponse(int ScreeningId, string MovieTitle, 
string CinemaName, string HallName, DateTime StartsAtUtc, string Status,
int GridRows, int GridColumns, List<ScreeningSeatResponse> ScreeningSeats);

public record ScreeningSeatResponse(int SeatId, string Status, decimal Price, int GridRow, 
int GridColumn, string RowLabel, int Number, int Width, string SeatTypeCode);
public static class ScreeningExtensions
{
    public static ScreeningResponse ToScreeningResponse(this Screening screening)
    {
        return new ScreeningResponse(
            screening.Id,
            screening.MovieId,
            screening.HallId,
            screening.StartsAtUtc,
            screening.EndsAtUtc,
            screening.BasePrice,
            screening.Status.ToString());
    }
    public static ScreeningSeatsResponse ToScreeningSeatsResponse(this Screening screening)
    {
        return new ScreeningSeatsResponse(
            ScreeningId: screening.Id,
            MovieTitle: screening.Movie.Title,
            CinemaName: screening.Hall.Cinema.Name,
            HallName: screening.Hall.Name,
            StartsAtUtc: screening.StartsAtUtc,
            Status: screening.Status.ToString(),
            GridRows: screening.Hall.GridRows,
            GridColumns: screening.Hall.GridColumns,
            ScreeningSeats: screening.ScreeningSeats.
                OrderBy(ss => ss.Seat.GridRow).
                ThenBy(ss => ss.Seat.GridColumn).
                Select(ss => new ScreeningSeatResponse(
                    SeatId: ss.Seat.Id,
                    Status: ss.GetScreeningSeatStatus().ToString(),
                    Price: ss.Screening.BasePrice + ss.Seat.SeatType.Surcharge,
                    GridRow: ss.Seat.GridRow,
                    GridColumn: ss.Seat.GridColumn,
                    RowLabel: ss.Seat.RowLabel,
                    Number: ss.Seat.Number,
                    Width: ss.Seat.SeatType.Width,
                    SeatTypeCode: ss.Seat.SeatType.Code
                )).ToList()

        );
            
    }
    public static ScreeningSeatStatus GetScreeningSeatStatus(this ScreeningSeat screeningSeat)
    {
        if(screeningSeat.Status==ScreeningSeatStatus.Held && screeningSeat.HeldUntilUtc < DateTime.UtcNow)
        {
            return ScreeningSeatStatus.Available;
        }
        return screeningSeat.Status;
    }
}