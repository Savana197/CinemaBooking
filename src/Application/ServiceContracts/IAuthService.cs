using System;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Application.ServiceContracts;

public interface IAuthService
{
    Task<AuthResponse> Login(LoginRequest request, CancellationToken cancellationToken);
    Task<AuthResponse> Register(RegisterRequest request, CancellationToken cancellationToken);
    Task RegisterWorker(RegisterRequest request, CancellationToken cancellationToken);
}
