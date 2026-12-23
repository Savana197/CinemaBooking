using System;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.Repositories;

public class HallRepository : IHallRepository
{
    private readonly AppDbContext _context;

    public HallRepository(AppDbContext context)
    {
        _context = context;
    }
    public void AddHall(Hall hall)
    {
        _context.Add(hall);
    }

    public Task<List<Hall>> GetAllHalls(int cinemaId, bool includeInactive, CancellationToken cancellationToken)
    {
        IQueryable<Hall> query = _context.Halls.AsNoTracking().Where(h => h.CinemaId == cinemaId);
        if (!includeInactive) query = query.Where(h => h.IsActive);
        return query.OrderBy(h => h.Name).ToListAsync(cancellationToken);
    }

    public Task<Hall?> GetHallById(int id, CancellationToken cancellationToken)
    {
        return _context.Halls.Where(h => h.Id == id).Include(h => h.Seats).ThenInclude(s => s.SeatType).FirstOrDefaultAsync(cancellationToken);
    }

    public Task<Hall?> GetHallWithoutSeats(int id, CancellationToken cancellationToken)
    {
        return _context.Halls.Where(h => h.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> HallExists(string name, int cinemaId, int? excludeId, CancellationToken cancellationToken)
    {
        IQueryable<Hall> query = _context.Halls.Where(h => h.Name == name && h.CinemaId == cinemaId);
        if (excludeId.HasValue) query = query.Where(h => h.Id != excludeId);
        return query.AnyAsync(cancellationToken);
    }
    public Task LockHall(int hallId, CancellationToken cancellationToken)
    {
        return _context.Database.ExecuteSqlAsync(
            $"SELECT Id FROM Halls WITH (UPDLOCK) Where ID = {hallId}", cancellationToken);
    }
}
