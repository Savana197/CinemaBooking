using System;

namespace CinemaBooking.Domain.Entities;

public class Hall
{
    public int Id { get; set; }
    public int CinemaId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int GridRows { get; set; }
    public int GridColumns { get; set; }
    public bool IsActive { get; set; } = true;
    public Cinema Cinema { get; set; } = null!;
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<Screening> Screenings { get; set; } = new List<Screening>();
}
