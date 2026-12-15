using System;

namespace CinemaBooking.Domain.Entities;

public class Seat
{
    public int Id { get; set; }
    public int HallId { get; set; }
    public int SeatTypeId { get; set; }

    public string RowLabel { get; set; } = string.Empty;
    public int Number { get; set; }

    public int GridRow { get; set; }
    public int GridColumn { get; set; }
    
    public bool IsActive { get; set; } = true;

    public Hall Hall { get; set; } = null!;
    public SeatType SeatType { get; set; } = null!;
}
