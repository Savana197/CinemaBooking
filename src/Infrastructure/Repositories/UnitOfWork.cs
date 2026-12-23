using System;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Infrastructure.Data;

namespace CinemaBooking.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        await action();
        await transaction.CommitAsync(cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken=default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
