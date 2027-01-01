using System;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Application.ServiceContracts;

public interface ITicketService
{
    public Task<TicketCheckInResponse> CheckIn(TicketCheckInRequest request, CancellationToken cancellationToken);
}
