using System;

namespace CinemaBooking.Domain.Entities;

public class SeatType
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty; //STANTARD, VIP, LOVE, WHEELCHAIR
    public string Name { get; set; } = string.Empty; //e.g. Love seat (for couple)
    public decimal Surcharge { get; set; }
    public int Width { get; set; } = 1;
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
}
