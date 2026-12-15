using System;

namespace CinemaBooking.Domain.Entities;

public enum BookingStatus { Confirmed, Cancelled }
public class Booking
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int ScreeningId { get; set; }
    public Guid? SeatHoldId { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public decimal TotalPrice { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;

    public Screening Screening { get; set; } = null!;
    public SeatHold? SeatHold { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
