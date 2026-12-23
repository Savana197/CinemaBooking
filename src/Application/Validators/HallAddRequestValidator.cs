using System;
using CinemaBooking.Application.DTO;
using FluentValidation;

namespace CinemaBooking.Application.Validators;

public class HallAddRequestValidator : AbstractValidator<HallAddRequest>
{
    public HallAddRequestValidator()
    {
        RuleFor(x => x.CinemaId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.GridColumns).NotEmpty().InclusiveBetween(4,200);
        RuleFor(x => x.GridRows).NotEmpty().InclusiveBetween(1,50);
        RuleFor(x => x.Rows)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must((request, rows) => rows.Count <= request.GridRows)
                .WithMessage("Number of rows can't be greater than GridRows.")
            .Must(rows => rows.Any(row => row != null && row.Any(seat => seat != null)))
                .WithMessage("Hall must have at least one seat.");
        RuleForEach(x => x.Rows)
            .NotNull()
                .WithMessage("A row can't be null. Use an empty list for an empty row.")
            .ForEach(seat => seat.MaximumLength(20));
    }
}
