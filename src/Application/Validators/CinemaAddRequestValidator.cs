using System;
using CinemaBooking.Application.DTO;
using FluentValidation;

namespace CinemaBooking.Application.Validators;

public class CinemaAddRequestValidator : AbstractValidator<CinemaAddRequest>
{
    public CinemaAddRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(200);
    }
}
