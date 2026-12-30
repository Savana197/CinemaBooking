using System;
using CinemaBooking.Application.DTO;
using FluentValidation;

namespace CinemaBooking.Application.Validators;

public class HoldAddRequestValidator : AbstractValidator<HoldAddRequest>
{
    public HoldAddRequestValidator()
    {
        RuleFor(h => h.ScreeningId).GreaterThan(0);
        RuleFor(h => h.SeatIds)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(seatIds =>
            {
                HashSet<int> seats = new();
                foreach(var seat in seatIds)
                {
                    if (seats.Contains(seat)) return false;
                    seats.Add(seat);
                }
                return true;
            })
                .WithMessage("One seat for screening can be held only once")
            .Must(seatIds =>
            {
                foreach(var seat in seatIds)
                {
                    if (seat<=0) return false;
                }
                return true;
            })
                .WithMessage("Seat id must be greater than 0")
            .Must(seatIds => seatIds.Count <= 10)
                .WithMessage("You can't hold more than 10 seats at a time");
    }
}
