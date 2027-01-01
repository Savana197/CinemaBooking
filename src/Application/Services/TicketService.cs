using System;
using CinemaBooking.Application.DTO;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Domain.Entities;
using FluentValidation;

namespace CinemaBooking.Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ICurrentUser _user;
    private readonly IValidator<TicketCheckInRequest> _ticketCheckInValidator;

    public TicketService(ITicketRepository ticketRepository, ICurrentUser user,
    IValidator<TicketCheckInRequest> ticketCheckInValidator)
    {
        _ticketRepository = ticketRepository;
        _user = user;
        _ticketCheckInValidator = ticketCheckInValidator;

    }
    public async Task<TicketCheckInResponse> CheckIn(TicketCheckInRequest request, CancellationToken cancellationToken)
    {
        await _ticketCheckInValidator.ValidateAndThrowAsync(request, cancellationToken);

        DateTime now = DateTime.UtcNow;

        Guid userId = _user.CurrentUserId();

        Ticket ticket = await _ticketRepository.GetTicketByQrToken(request.QrToken, cancellationToken) ?? throw new NotFoundException("Ticket for supplied QrToken doesn't exist");

        Screening screening = ticket.Booking.Screening;

        if (ticket.IsCancelled) throw new ConflictException("This ticket has been cancelled");
        if (screening.Status != ScreeningStatus.Scheduled) throw new ConflictException("The screening for this ticket has been cancelled");
        if (now < screening.StartsAtUtc.AddHours(-1)) throw new ConflictException("It's too early to check in for this screening");
        if (now > screening.EndsAtUtc) throw new ConflictException("The screening for this ticket has already ended");

        bool checkedIn = await _ticketRepository.CheckIn(ticket, now, userId, cancellationToken);
        if (!checkedIn) throw new ConflictException("This ticket has already been used");

        return new TicketCheckInResponse(
            MovieName: ticket.Booking.Screening.Movie.Title,
            HallName: ticket.Booking.Screening.Hall.Name,
            StartsAtUtc: ticket.Booking.Screening.StartsAtUtc,
            RowLabel: ticket.ScreeningSeat.Seat.RowLabel,
            Number: ticket.ScreeningSeat.Seat.Number,
            SeatTypeCode: ticket.ScreeningSeat.Seat.SeatType.Code
        );
    }
}
