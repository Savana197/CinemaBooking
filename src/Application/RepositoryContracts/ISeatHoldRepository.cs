using System;
using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.RepositoryContracts;

public interface ISeatHoldRepository
{
    Task<SeatHold?> GetActiveHold(Guid userId, int ScreeningId, CancellationToken cancellationToken);
    Task<SeatHold?> GetHoldById(Guid id, CancellationToken cancellationToken);
    Task<SeatHold?> GetHoldByIdWithDetails(Guid id, CancellationToken cancellationToken);
    Task<int> ExpireHolds(DateTime now, CancellationToken cancellationToken);
}
