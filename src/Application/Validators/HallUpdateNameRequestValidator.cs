using System;
using CinemaBooking.Application.DTO;
using FluentValidation;

namespace CinemaBooking.Application.Validators;

public class HallUpdateNameRequestValidator : AbstractValidator<HallUpdateNameRequest>
{
    public HallUpdateNameRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
    }
}
