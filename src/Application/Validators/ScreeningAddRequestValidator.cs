using System;
using CinemaBooking.Application.DTO;
using FluentValidation;

namespace CinemaBooking.Application.Validators;

public class ScreeningAddRequestValidator : AbstractValidator<ScreeningAddRequest>
{
    public ScreeningAddRequestValidator()
    {
        RuleFor(s => s.MovieId).GreaterThan(0);
        RuleFor(s => s.HallId).GreaterThan(0);
        RuleFor(s => s.StartsAtUtc)
            .Cascade(CascadeMode.Stop)
            .Must(d => d.Kind == DateTimeKind.Utc)
                .WithMessage("StartsAtUtc must be in UTC")
            .GreaterThanOrEqualTo(_ => DateTime.UtcNow.AddHours(1));
        RuleFor(s => s.BasePrice).GreaterThan(0).LessThan(10000).PrecisionScale(10, 2, true);
    }
}
