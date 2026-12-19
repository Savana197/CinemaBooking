using System;

namespace CinemaBooking.Application.RepositoryContracts;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken=default);
}
