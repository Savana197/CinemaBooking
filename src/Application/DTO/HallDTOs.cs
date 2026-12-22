using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.DTO;

public record HallAddRequest(int CinemaId, string Name,
int GridRows, int GridColumns, List<List<string?>> Rows);
public record HallUpdateNameRequest(string Name);
public record HallResponse(int Id, int CinemaId, string Name, int GridRows, int GridColumns, bool IsActive, List<SeatResponse> Seats);

public record HallSummaryResponse(int Id, int CinemaId, string Name, int GridRows, int GridColumns, bool IsActive);
public record SeatResponse(int Id, string RowLabel, int Number, int GridRow, int GridColumn, string SeatTypeCode, int Width, bool IsActive);

public static class HallExtensions
{
    public static HallResponse ToHallResponse(this Hall hall) => new(
        Id: hall.Id,
        CinemaId: hall.CinemaId,
        Name: hall.Name,
        GridRows: hall.GridRows,
        GridColumns: hall.GridColumns,
        IsActive: hall.IsActive,
        Seats: hall.Seats.OrderBy(s => s.GridRow).ThenBy(s => s.GridColumn).Select(s => new SeatResponse(
            Id: s.Id,
            RowLabel: s.RowLabel,
            Number: s.Number,
            GridRow: s.GridRow,
            GridColumn: s.GridColumn,
            SeatTypeCode: s.SeatType.Code,
            Width: s.SeatType.Width,
            IsActive: s.IsActive)).ToList());
    public static HallSummaryResponse ToHallSummaryResponse(this Hall hall) => new(
        Id: hall.Id,
        CinemaId: hall.CinemaId,
        Name: hall.Name,
        GridRows: hall.GridRows,
        GridColumns: hall.GridColumns,
        IsActive: hall.IsActive);
}