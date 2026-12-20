using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.Repositories;

public class SeatTypeRepository : ISeatTypeRepository
{
    private readonly AppDbContext _context;

    public SeatTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<SeatType>> GetAllSeatTypes(CancellationToken cancellationToken = default)
    {
        return _context.SeatTypes
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<SeatType?> GetSeatTypeById(int id, CancellationToken cancellationToken = default)
    {
        return _context.SeatTypes.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }
}
