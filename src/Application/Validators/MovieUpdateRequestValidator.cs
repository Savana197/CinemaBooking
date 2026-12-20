using System;
using CinemaBooking.Application.DTO;
using FluentValidation;

namespace CinemaBooking.Application.Validators;

public class MovieUpdateRequestValidator : AbstractValidator<MovieUpdateRequest>
{
    public MovieUpdateRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.AgeRating).MaximumLength(10);
        RuleFor(x => x.PosterUrl).MaximumLength(500);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(1, 600);
    }
}
