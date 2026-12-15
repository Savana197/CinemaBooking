using System;

namespace CinemaBooking.Domain.Entities;

public enum ScreeningStatus {Scheduled, Cancelled}
public class Screening
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int HallId { get; set; }

    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }

    public decimal BasePrice { get; set; }
    public ScreeningStatus Status { get; set; } = ScreeningStatus.Scheduled;
    public byte[] RowVersion { get; set; } = null!; //for optimistic concurrency

    public Movie Movie { get; set; } = null!;
    public Hall Hall { get; set; } = null!;
    public ICollection<ScreeningSeat> ScreeningSeats { get; set; } = new List<ScreeningSeat>();
}
