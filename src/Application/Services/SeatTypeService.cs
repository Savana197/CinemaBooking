using CinemaBooking.Application.DTO;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Domain.Entities;
using FluentValidation;

namespace CinemaBooking.Application.Services;

public class SeatTypeService : ISeatTypeService
{
    private readonly ISeatTypeRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<SeatTypeUpdateRequest> _updateValidator;

    public SeatTypeService(
        ISeatTypeRepository repository,
        IUnitOfWork unitOfWork,
        IValidator<SeatTypeUpdateRequest> updateValidator)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _updateValidator = updateValidator;
    }

    public async Task<List<SeatTypeResponse>> GetAllSeatTypes(CancellationToken cancellationToken = default)
    {
        List<SeatType> seatTypes = await _repository.GetAllSeatTypes(cancellationToken);
        return seatTypes.Select(s => s.ToSeatTypeResponse()).ToList();
    }

    public async Task<SeatTypeResponse> GetSeatTypeById(int id, CancellationToken cancellationToken = default)
    {
        SeatType seatType = await GetExisting(id, cancellationToken);
        return seatType.ToSeatTypeResponse();
    }

    public async Task<SeatTypeResponse> UpdateSeatType(int id, SeatTypeUpdateRequest request, CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        SeatType seatType = await GetExisting(id, cancellationToken);

        // Code and Width are fixed: the seat map and pricing logic rely on them
        seatType.Name = request.Name.Trim();
        seatType.Surcharge = request.Surcharge;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return seatType.ToSeatTypeResponse();
    }

    private async Task<SeatType> GetExisting(int id, CancellationToken cancellationToken)
    {
        SeatType? seatType = await _repository.GetSeatTypeById(id, cancellationToken);
        if (seatType == null)
        {
            throw new NotFoundException($"Seat type with id {id} doesn't exist");
        }
        return seatType;
    }
}
