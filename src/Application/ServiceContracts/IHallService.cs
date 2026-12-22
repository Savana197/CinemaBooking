using System;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Application.ServiceContracts;

public interface IHallService
{
    public Task<HallResponse> AddHall(HallAddRequest request, CancellationToken cancellationToken);
    public Task<HallResponse> GetHallById(int id, CancellationToken cancellationToken);
    public Task<List<HallSummaryResponse>> GetAllHalls(int cinemaId, bool includeInactive, CancellationToken cancellationToken);
    public Task<HallSummaryResponse> UpdateHallName(int id, HallUpdateNameRequest request, CancellationToken cancellationToken);
    public Task ActivateHall(int id, CancellationToken cancellationToken);
    public Task DeactivateHall(int id, CancellationToken cancellationToken);
}
