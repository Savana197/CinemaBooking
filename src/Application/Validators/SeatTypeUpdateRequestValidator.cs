using CinemaBooking.Application.DTO;
using FluentValidation;

namespace CinemaBooking.Application.Validators;

public class SeatTypeUpdateRequestValidator : AbstractValidator<SeatTypeUpdateRequest>
{
    public SeatTypeUpdateRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Surcharge).GreaterThanOrEqualTo(0);
    }
}
