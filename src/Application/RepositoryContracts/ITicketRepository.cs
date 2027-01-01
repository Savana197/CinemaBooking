using System;
using CinemaBooking.Domain.Entities;

namespace CinemaBooking.Application.RepositoryContracts;

public interface ITicketRepository
{
    Task<Ticket?> GetTicketByQrToken(string qrToken, CancellationToken cancellationToken);
    Task<bool> CheckIn(Ticket ticket, DateTime now, Guid userId, CancellationToken cancellationToken);
}
