using System;
using CinemaBooking.Application.DTO;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Domain.Entities;
using FluentValidation;

namespace CinemaBooking.Application.Services;

public class MovieService : IMovieService
{
    private readonly IValidator<MovieAddRequest> _addValidator;
    private readonly IValidator<MovieUpdateRequest> _updateValidator;
    private readonly IMovieRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public MovieService(IValidator<MovieAddRequest> addValidator, IValidator<MovieUpdateRequest> updateValidator, IMovieRepository repository, IUnitOfWork unitOfWork)
    {
        _addValidator = addValidator;
        _updateValidator = updateValidator;
        _repository = repository;
        _unitOfWork = unitOfWork;
    }
    public async Task ActivateMovie(int id, CancellationToken cancellationToken = default)
    {
        Movie? movie = await _repository.GetMovieById(id, cancellationToken);
        if (movie == null)
        {
            throw new NotFoundException($"Movie with id = {id} doesn't exist");
        }
        movie.IsActive = true;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<MovieResponse> AddMovie(MovieAddRequest request, CancellationToken cancellationToken = default)
    {
        await _addValidator.ValidateAndThrowAsync(request, cancellationToken);
        Movie movie = request.ToMovie();
        bool exists = await _repository.MovieExists(movie.Title, movie.ReleaseDate, null, cancellationToken);
        if (exists && movie.ReleaseDate != null)
        {
            throw new ConflictException($"Movie \"{movie.Title}\" released in {movie.ReleaseDate} already exists");
        }
        else if (exists)
        {
            throw new ConflictException($"Movie \"{movie.Title}\" already exists");
        }
        _repository.AddMovie(movie);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return movie.ToMovieResponse();
    }

    public async Task DeactivateMovie(int id, CancellationToken cancellationToken = default)
    {
        Movie? movie = await _repository.GetMovieById(id, cancellationToken);
        if (movie == null)
        {
            throw new NotFoundException($"Movie with id = {id} doesn't exist");
        }
        movie.IsActive = false;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<MovieResponse>> GetAllMovies(string? title, bool includeInactive, CancellationToken cancellationToken = default)
    {
        List<Movie> movies = await _repository.GetAllMovies(title?.Trim(), includeInactive, cancellationToken);
        return movies.Select(m => m.ToMovieResponse()).ToList();
    }

    public async Task<MovieResponse> GetMovieById(int id, CancellationToken cancellationToken = default)
    { 
        Movie? movie = await _repository.GetMovieById(id, cancellationToken);
        if (movie == null)
        {
            throw new NotFoundException($"Movie with id = {id} doesn't exist");
        }
        return movie.ToMovieResponse();
    }

    public async Task<MovieResponse> UpdateMovie(int id, MovieUpdateRequest request, CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        Movie? movie = await _repository.GetMovieById(id, cancellationToken);
        if (movie == null)
        {
            throw new NotFoundException($"Movie with id = {id} doesn't exist");
        }
        movie.Title = request.Title.Trim();
        movie.Description = request.Description?.Trim();
        movie.DurationMinutes = request.DurationMinutes;
        movie.AgeRating = request.AgeRating?.Trim();
        movie.ReleaseDate = request.ReleaseDate;
        movie.PosterUrl = request.PosterUrl?.Trim();
        bool exists = await _repository.MovieExists(movie.Title, movie.ReleaseDate, movie.Id, cancellationToken);
        if (exists && movie.ReleaseDate != null)
        {
            throw new ConflictException($"Movie \"{movie.Title}\" released in {movie.ReleaseDate} already exists");
        }
        else if (exists)
        {
            throw new ConflictException($"Movie \"{movie.Title}\" already exists");
        }
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return movie.ToMovieResponse();
    }
}
