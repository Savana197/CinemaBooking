

namespace CinemaBooking.Application.DTO;

    public record RegisterRequest(string Email, string Password, string ConfirmPassword, string FirstName, string LastName);
    public record LoginRequest(string Email, string Password);
    public record AuthResponse(string Token, DateTime ExpiresAtUtc, Guid UserId, string Email, string FirstName, string LastName, List<string> Roles);