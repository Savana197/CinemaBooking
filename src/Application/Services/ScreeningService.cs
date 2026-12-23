using System;
using CinemaBooking.Application.DTO;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Domain.Entities;
using FluentValidation;

namespace CinemaBooking.Application.Services;

public class ScreeningService : IScreeningService
{
    private readonly IValidator<ScreeningAddRequest> _screeningAddValidator;
    private readonly IMovieRepository _movieRepository;
    private readonly IHallRepository _hallRepository;
    private readonly IScreeningRepository _screeningRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICinemaRepository _cinemaRepository;

    public ScreeningService(IValidator<ScreeningAddRequest> screeningAddValidator,
        IMovieRepository movieRepository, IHallRepository hallRepository, 
        IScreeningRepository screeningRepository, IUnitOfWork unitOfWork,
        ICinemaRepository cinemaRepository)
    {
        _screeningAddValidator = screeningAddValidator;
        _movieRepository = movieRepository;
        _hallRepository = hallRepository;
        _screeningRepository = screeningRepository;
        _unitOfWork = unitOfWork;
        _cinemaRepository = cinemaRepository;
    }
    public async Task<ScreeningResponse> AddScreening(ScreeningAddRequest request, CancellationToken cancellationToken)
    {
        await _screeningAddValidator.ValidateAndThrowAsync(request, cancellationToken);

        Movie movie = await _movieRepository.GetMovieById(request.MovieId, cancellationToken) ?? throw new NotFoundException($"Movie with id = {request.MovieId} doesn't exist");
        if(!movie.IsActive) throw new ConflictException($"Movie with id = {movie.Id} isn't active");

        Hall hall = await _hallRepository.GetHallById(request.HallId,cancellationToken) ?? throw new NotFoundException($"Hall with id = {request.HallId} doesn't exist");
        if(!hall.IsActive) throw new ConflictException($"Hall with id = {hall.Id} isn't active");
        
        Cinema cinema = await _cinemaRepository.GetCinemaById(hall.CinemaId, cancellationToken) ?? throw new NotFoundException($"Cinema with id = {hall.CinemaId} doesn't exit");
        if(!cinema.IsActive) throw new ConflictException($"Cinema with id = {hall.CinemaId} is not active");

        const int breakBetweenScreenings = 15;
        DateTime endsAtUtc = request.StartsAtUtc.AddMinutes(movie.DurationMinutes+breakBetweenScreenings);

        Screening toAdd = request.ToScreening();
        toAdd.EndsAtUtc = endsAtUtc;
        toAdd.ScreeningSeats = hall.Seats.Where(s => s.IsActive).Select(s => new ScreeningSeat(){SeatId = s.Id}).ToList();

        await _unitOfWork.ExecuteInTransactionAsync(async () => {
            await _hallRepository.LockHall(hall.Id, cancellationToken);
            bool hasOverlap = await _screeningRepository.HasOverlap(hall.Id, request.StartsAtUtc, endsAtUtc, cancellationToken);
            if(hasOverlap) throw new ConflictException("Screening time overlaps with other screenings");

            _screeningRepository.AddScreening(toAdd);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }, cancellationToken);
        
        return toAdd.ToScreeningResponse();
    }

    public async Task CancelScreening(int id, CancellationToken cancellationToken)
    {
        Screening toCancel = await _screeningRepository.GetScreeningById(id, cancellationToken) ?? throw new NotFoundException($"Screening with id = {id} doesn't exist");
        if(toCancel.Status==ScreeningStatus.Cancelled) throw new ConflictException($"Screening with id = {id} is already cancelled");
        toCancel.Status = ScreeningStatus.Cancelled;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<ScreeningResponse>> GetAllScreenings(int? cinemaId, int? hallId, int? movieId, DateTime? fromUtc, DateTime? toUtc, bool includeCancelled, CancellationToken cancellationToken)
    {
        List<Screening> screenings = await _screeningRepository.GetAllScreenings(cinemaId, hallId, movieId, fromUtc, toUtc, includeCancelled, cancellationToken);
        return screenings.Select(s => s.ToScreeningResponse()).ToList();
    }

    public async Task<ScreeningResponse> GetScreeningById(int id, CancellationToken cancellationToken)
    {
        Screening screening = await _screeningRepository.GetScreeningById(id, cancellationToken) ?? throw new NotFoundException($"Screening with id={id} doesnt't exist");
        return screening.ToScreeningResponse();
    }

    public async Task<ScreeningSeatsResponse> GetScreeningSeats(int id, CancellationToken cancellationToken)
    {
        Screening screeningWithSeats = await _screeningRepository.GetScreeningWithSeats(id, cancellationToken) ?? throw new NotFoundException($"Screening with id={id} doesnt't exist");
        return screeningWithSeats.ToScreeningSeatsResponse();
    }
}
