using System;
using CinemaBooking.Application.DTO;
using FluentValidation;

namespace CinemaBooking.Application.Validators;

public class BookingAddRequestValidator : AbstractValidator<BookingAddRequest>
{
    public BookingAddRequestValidator()
    {
        RuleFor(b => b.HoldId).NotEmpty();
    }
}
