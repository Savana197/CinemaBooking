using System;
using CinemaBooking.Application.DTO;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Domain.Entities;
using FluentValidation;

namespace CinemaBooking.Application.Services;

public class SeatHoldService : ISeatHoldService
{
    private static readonly int _holdDuration = 10;
    private readonly ICurrentUser _user;
    private readonly IValidator<HoldAddRequest> _holdAddValidator;
    private readonly IScreeningRepository _screeningRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISeatHoldRepository _seatHoldRepository;

    public SeatHoldService(ICurrentUser user, IValidator<HoldAddRequest> holdAddValidator,
    IScreeningRepository screeningRepository, IUnitOfWork unitOfWork, ISeatHoldRepository seatHoldRepository)
    {
        _user = user;
        _holdAddValidator = holdAddValidator;
        _screeningRepository = screeningRepository;
        _unitOfWork = unitOfWork;
        _seatHoldRepository = seatHoldRepository;
    }
    public async Task<HoldResponse> HoldSeats(HoldAddRequest request, CancellationToken cancellationToken)
    {
        await _holdAddValidator.ValidateAndThrowAsync(request, cancellationToken);

        DateTime now = DateTime.UtcNow;

        Guid userId = _user.CurrentUserId();
        
        Screening screening = new();
        SeatHold seatHold = new();
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            screening = await _screeningRepository.GetScreeningWithSomeSeats(request.ScreeningId, request.SeatIds, cancellationToken) ?? throw new NotFoundException($"Screening with id={request.ScreeningId} doesn't exist");
            if (screening.ScreeningSeats.Count != request.SeatIds.Count) throw new NotFoundException("One or more seats don't exist in this screening");
            if (screening.Status == ScreeningStatus.Cancelled) throw new ConflictException($"Screening with id={request.ScreeningId} is cancelled");
            if (screening.StartsAtUtc < now) throw new ConflictException($"Screening with id={request.ScreeningId} has already started");
            
            seatHold.ScreeningId = screening.Id;
            seatHold.UserId = userId;
            seatHold.CreatedAtUtc = now;
            seatHold.ExpiresAtUtc = now.AddMinutes(_holdDuration);

            SeatHold? activeHold = await _seatHoldRepository.GetActiveHold(userId, screening.Id, cancellationToken);
            if(activeHold!=null && activeHold.ExpiresAtUtc>now) throw new ConflictException($"You already have an active hold for this screening");
            if(activeHold!=null && activeHold.ExpiresAtUtc <= now)
            {
                activeHold.Status = SeatHoldStatus.Expired;
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            foreach (var screeningSeat in screening.ScreeningSeats)
            {
                if (screeningSeat.Status == ScreeningSeatStatus.Sold || screeningSeat.Status == ScreeningSeatStatus.Blocked) throw new ConflictException($"Seat with id={screeningSeat.SeatId} is not available");
                if (screeningSeat.Status == ScreeningSeatStatus.Held && screeningSeat.HeldUntilUtc > now) throw new ConflictException($"Seat with id={screeningSeat.SeatId} is not available");
                screeningSeat.Status = ScreeningSeatStatus.Held;
                screeningSeat.HeldUntilUtc = seatHold.ExpiresAtUtc;
                screeningSeat.SeatHold = seatHold;
            }
            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (ConcurrencyException)
            {
                throw new ConflictException("One or more seats have already been taken for this screening");
            }
            catch (DuplicateException)
            {
                throw new ConflictException("One user can only have one holding per screening");
            }
            
        }, cancellationToken);
        
        return new HoldResponse(
            Id: seatHold.Id,
            ScreeningId: screening.Id,
            ExpiresAtUtc: seatHold.ExpiresAtUtc,
            Seats: screening.ScreeningSeats.Select(ss => new HeldSeatResponse(
                SeatId: ss.SeatId,
                RowLabel: ss.Seat.RowLabel,
                Number: ss.Seat.Number,
                SeatTypeCode: ss.Seat.SeatType.Code,
                Price: screening.BasePrice + ss.Seat.SeatType.Surcharge
            )).ToList(),
            TotalPrice: screening.ScreeningSeats.Sum(ss =>
            
                screening.BasePrice + ss.Seat.SeatType.Surcharge
            )
        );



    }

    public async Task ReleaseHold(Guid id, CancellationToken cancellationToken)
    {
       Guid userId = _user.CurrentUserId();
       SeatHold hold = await _seatHoldRepository.GetHoldById(id, cancellationToken) ?? throw new NotFoundException($"Hold with id={id} doesn't exist");
       if(hold.UserId!=userId) throw new NotFoundException($"Hold with id={id} doesn't exist");
       if(hold.Status!=SeatHoldStatus.Active) throw new ConflictException("Only active holds can be released");
       hold.Status = SeatHoldStatus.Released;
       foreach (var screeningSeat in hold.ScreeningSeats)
        {
            screeningSeat.Status=ScreeningSeatStatus.Available;
            screeningSeat.HeldUntilUtc = null;
            screeningSeat.SeatHold = null;
        }
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConcurrencyException)
        {
            throw new ConflictException("Only active holds can be released");
        }
        
    }
}
