using System;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.Repositories;

public class MovieRepository : IMovieRepository
{
    private readonly AppDbContext _context;

    public MovieRepository(AppDbContext context)
    {
        _context = context;
    }
    public void AddMovie(Movie movie)
    {
        _context.Movies.Add(movie);
    }

    public Task<List<Movie>> GetAllMovies(string? title, bool includeInactive, CancellationToken cancellationToken = default)
    {
        IQueryable<Movie> query = _context.Movies.AsNoTracking();
        if(!string.IsNullOrWhiteSpace(title)) query = query.Where(m => m.Title.Contains(title));
        if(!includeInactive) query = query.Where(m => m.IsActive);
        query = query.OrderBy(m => m.Title);
        return query.ToListAsync(cancellationToken);
    }

    public Task<Movie?> GetMovieById(int id, CancellationToken cancellationToken = default)
    {
        return _context.Movies.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public Task<bool> MovieExists(string title, DateOnly? releaseDate, int? excludeId, CancellationToken cancellationToken = default)
    {
        IQueryable<Movie> query = _context.Movies.Where(m => m.Title == title && m.ReleaseDate == releaseDate);
        if(excludeId != null) query = query.Where(m => m.Id != excludeId);
        return query.AnyAsync(cancellationToken);
    }
}
