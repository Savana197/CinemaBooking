using System;
using CinemaBooking.Application.DTO;
using FluentValidation;

namespace CinemaBooking.Application.Validators;

public class TicketCheckInRequestValidator : AbstractValidator<TicketCheckInRequest>
{
    public TicketCheckInRequestValidator()
    {
        RuleFor(t => t.QrToken).NotEmpty().Length(32,32);
    }
}
