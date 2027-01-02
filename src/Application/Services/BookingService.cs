using System;
using System.Security.Cryptography;
using CinemaBooking.Application.DTO;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Domain.Entities;
using FluentValidation;

namespace CinemaBooking.Application.Services;

public class BookingService : IBookingService
{
    private readonly ISeatHoldRepository _seatHoldRepository;
    private readonly IValidator<BookingAddRequest> _bookingAddValidator;
    private readonly ICurrentUser _user;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBookingRepository _bookingRepository;

    public BookingService(ISeatHoldRepository seatHoldRepository,
    IValidator<BookingAddRequest> bookingAddValidator, ICurrentUser user,
    IUnitOfWork unitOfWork, IBookingRepository bookingRepository)
    {
        _seatHoldRepository = seatHoldRepository;
        _bookingAddValidator = bookingAddValidator;
        _user = user;
        _unitOfWork = unitOfWork;
        _bookingRepository = bookingRepository;
    }
    public async Task<BookingResponse> CreateBooking(BookingAddRequest request, CancellationToken cancellationToken)
    {
        await _bookingAddValidator.ValidateAndThrowAsync(request, cancellationToken);

        DateTime now = DateTime.UtcNow;

        Guid userId = _user.CurrentUserId();

        SeatHold hold = await _seatHoldRepository.GetHoldByIdWithDetails(request.HoldId, cancellationToken) ?? throw new NotFoundException($"Hold with id={request.HoldId} doesn't exist");
        if (hold.UserId != userId) throw new NotFoundException($"Hold with id={request.HoldId} doesn't exist");
        if (hold.Screening.Status != ScreeningStatus.Scheduled) throw new ConflictException($"Screening for hold with id={request.HoldId} has been cancelled");
        if (hold.Status == SeatHoldStatus.Converted) throw new ConflictException($"Hold with id={request.HoldId} is already converted");
        if (hold.Status == SeatHoldStatus.Released) throw new ConflictException($"Hold with id={request.HoldId} is released");
        if (hold.ExpiresAtUtc <= now) throw new ConflictException($"Hold with id={request.HoldId} has expired");

        Booking booking = new()
        {
            UserId = userId,
            Screening = hold.Screening,
            SeatHoldId = hold.Id,
            CreatedAtUtc = now,
            TotalPrice = hold.ScreeningSeats.Sum(ss =>
            hold.Screening.BasePrice + ss.Seat.SeatType.Surcharge
            ),
            Tickets = hold.ScreeningSeats.Select(ss => new Ticket()
            {
                QrToken = RandomNumberGenerator.GetHexString(32),
                ScreeningSeatId = ss.Id,
                Price = hold.Screening.BasePrice + ss.Seat.SeatType.Surcharge,
                ScreeningSeat = ss
            }).ToList()
        };
        hold.Status = SeatHoldStatus.Converted;
        foreach (var screeningSeat in hold.ScreeningSeats)
        {
            screeningSeat.HeldUntilUtc = null;
            screeningSeat.SeatHoldId = null;
            screeningSeat.Status = ScreeningSeatStatus.Sold;
        }
        _bookingRepository.AddBooking(booking);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is ConcurrencyException or DuplicateException)
        {
            throw new ConflictException("This hold can no longer be booked");
        }

        return booking.ToBookingResponse();

    }

    public async Task<BookingResponse> GetBookingById(Guid id, CancellationToken cancellationToken)
    {
        Guid userId = _user.CurrentUserId();
        Booking booking = await _bookingRepository.GetBookingById(id, cancellationToken) ?? throw new NotFoundException($"Booking with id={id} doesn't exist");
        if(booking.UserId!=userId) throw new NotFoundException($"Booking with id={id} doesn't exist");
        return booking.ToBookingResponse();
    }

    public async Task<List<BookingResponse>> GetBookings(CancellationToken cancellationToken)
    {
        Guid userId = _user.CurrentUserId();
        List<Booking> bookings = await _bookingRepository.GetBookings(userId, cancellationToken);
        return bookings.Select(b => b.ToBookingResponse()).ToList();
    }
}
