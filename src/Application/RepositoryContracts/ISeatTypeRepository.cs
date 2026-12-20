using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.RepositoryContracts;

public interface ISeatTypeRepository
{
    Task<List<SeatType>> GetAllSeatTypes(CancellationToken cancellationToken = default);
    Task<SeatType?> GetSeatTypeById(int id, CancellationToken cancellationToken = default);
}
