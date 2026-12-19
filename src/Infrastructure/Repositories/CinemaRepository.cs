using System;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.Repositories;

public class CinemaRepository : ICinemaRepository
{
    private readonly AppDbContext _context;
    public CinemaRepository(AppDbContext context)
    {
        _context = context;
    }
    public void AddCinema(Cinema cinema)
    {
        _context.Cinemas.Add(cinema);
    }

    public async Task<bool> CinemaExists(string city, string name, int? excludeId, CancellationToken cancellationToken = default)
    {
        if (excludeId != null)
        {
            return await _context.Cinemas.AnyAsync(c => c.City == city && c.Name == name && c.Id != excludeId, cancellationToken);
        }
        else
        {
            return await _context.Cinemas.AnyAsync(c => c.City == city && c.Name == name, cancellationToken);
        }
    }

    public Task<List<Cinema>> GetAllCinemas(string? city, bool includeInactive, CancellationToken cancellationToken = default)
    {
        IQueryable<Cinema> query = _context.Cinemas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(c => c.City == city);
        }
        if (!includeInactive)
        {
            query = query.Where(c => c.IsActive);
        }
        query = query.OrderBy(c => c.City).ThenBy(c => c.Name);
        return query.ToListAsync(cancellationToken);
    }

    public Task<Cinema?> GetCinemaById(int id, CancellationToken cancellationToken = default)
    {
        return _context.Cinemas.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }


}
