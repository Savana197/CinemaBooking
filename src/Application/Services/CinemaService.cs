using System;
using CinemaBooking.Application.DTO;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Domain.Entities;
using FluentValidation;

namespace CinemaBooking.Application.Services;

public class CinemaService : ICinemaService
{
    private readonly ICinemaRepository _cinemaRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CinemaAddRequest> _addValidator;
    private readonly IValidator<CinemaUpdateRequest> _updateValidator;

    public CinemaService(ICinemaRepository cinemaRepository, IUnitOfWork unitOfWork, IValidator<CinemaAddRequest> addValidator, IValidator<CinemaUpdateRequest>  updateValidator)
    {
        _cinemaRepository = cinemaRepository;
        _unitOfWork = unitOfWork;
        _addValidator = addValidator;
        _updateValidator = updateValidator;
    }


    public async Task<CinemaResponse> AddCinema(CinemaAddRequest request, CancellationToken cancellationToken = default)
    {
        await _addValidator.ValidateAndThrowAsync(request, cancellationToken);
        Cinema cinema = request.ToCinema();
        bool exists = await _cinemaRepository.CinemaExists(cinema.City, cinema.Name, null, cancellationToken);
        if (exists)
        {
            throw new ConflictException($"{cinema.Name} cinema already exists in {cinema.City}");
        }
        _cinemaRepository.AddCinema(cinema);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return cinema.ToCinemaResponse();
    }


    public async Task<List<CinemaResponse>> GetAllCinemas(string? city, bool includeInactive, CancellationToken cancellationToken = default)
    {
        List<Cinema> cinemas = await _cinemaRepository.GetAllCinemas(city?.Trim(), includeInactive, cancellationToken);
        List<CinemaResponse> response = new(cinemas.Count);
        foreach (Cinema c in cinemas)
        {
            response.Add(c.ToCinemaResponse());
        }
        return response;
    }

    public async Task<CinemaResponse> GetCinemaById(int id, CancellationToken cancellationToken = default)
    {
        Cinema? cinema = await _cinemaRepository.GetCinemaById(id, cancellationToken);
        return cinema == null ? throw new NotFoundException("Cinema with supplied id doesn't exist") : cinema.ToCinemaResponse();
    }

    public async Task<CinemaResponse> UpdateCinema(int id, CinemaUpdateRequest request, CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        Cinema? toUpdate = await _cinemaRepository.GetCinemaById(id, cancellationToken);
        if (toUpdate == null)
        {
            throw new NotFoundException($"Cinema with id={id} doesn't exist");
        }
        toUpdate.City = request.City.Trim();
        toUpdate.Address = request.Address.Trim();
        toUpdate.Name = request.Name.Trim();
        bool exists = await _cinemaRepository.CinemaExists(toUpdate.City, toUpdate.Name, toUpdate.Id, cancellationToken);
        if (exists) throw new ConflictException($"{toUpdate.Name} cinema already exists in {toUpdate.City}");
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return toUpdate.ToCinemaResponse();
    }
    public async Task ActivateCinema(int id, CancellationToken cancellationToken = default)
    {
        Cinema? toActivate = await _cinemaRepository.GetCinemaById(id, cancellationToken);
        if (toActivate == null)
        {
            throw new NotFoundException("Cinema with supplied id doesn't exist");
        }
        toActivate.IsActive = true;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
    public async Task DeactivateCinema(int id, CancellationToken cancellationToken = default)
    {
        Cinema? toDeactivate = await _cinemaRepository.GetCinemaById(id, cancellationToken);
        if (toDeactivate == null)
        {
            throw new NotFoundException("Cinema with supplied id doesn't exist");
        }
        toDeactivate.IsActive = false;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
