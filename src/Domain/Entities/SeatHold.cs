using System;

namespace CinemaBooking.Domain.Entities;

public enum SeatHoldStatus { Active, Converted, Released, Expired }
    
public class SeatHold
{
    public Guid Id { get; set; }
    public int ScreeningId { get; set; }
    public Guid UserId { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public SeatHoldStatus Status { get; set; } = SeatHoldStatus.Active;

    public Screening Screening { get; set; } = null!;
    public ICollection<ScreeningSeat> ScreeningSeats { get; set; } = new List<ScreeningSeat>();
}
