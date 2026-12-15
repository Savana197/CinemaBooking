using System;

namespace CinemaBooking.Domain.Entities;

public class Ticket
{
    public Guid Id { get; set; }
    public Guid BookingId { get; set; }
    public long ScreeningSeatId { get; set; }

    public decimal Price { get; set; }
    public string QrToken { get; set; } = string.Empty;
    public bool IsCancelled { get; set; }

    public DateTime? CheckedInAtUtc { get; set; }
    public Guid? CheckedInByUserId { get; set; }

    public Booking Booking { get; set; } = null!;
    public ScreeningSeat ScreeningSeat { get; set; } = null!;
}
