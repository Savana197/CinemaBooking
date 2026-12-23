using System;
using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.RepositoryContracts;

public interface IHallRepository
{
    public void AddHall(Hall hall);
    public Task<Hall?> GetHallById(int id, CancellationToken cancellationToken);
    public Task<bool> HallExists(string name, int cinemaId, int? excludeId, CancellationToken cancellationToken);
    public Task<List<Hall>> GetAllHalls(int cinemaId, bool includeInactive, CancellationToken cancellationToken);
    public Task<Hall?> GetHallWithoutSeats(int id, CancellationToken cancellationToken);
    public Task LockHall(int hallId, CancellationToken cancellationToken);
    
}
