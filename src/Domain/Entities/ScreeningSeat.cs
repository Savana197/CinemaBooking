using System;

namespace CinemaBooking.Domain.Entities;

public enum ScreeningSeatStatus { Available, Held, Sold, Blocked }

public class ScreeningSeat
{
    public long Id { get; set; }
    public int ScreeningId { get; set; }
    public int SeatId { get; set; }

    public ScreeningSeatStatus Status { get; set; } = ScreeningSeatStatus.Available;
    public Guid? SeatHoldId { get; set; }
    public DateTime? HeldUntilUtc { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public Screening Screening { get; set; } = null!;
    public Seat Seat { get; set; } = null!;
    public SeatHold? SeatHold { get; set; }
}
