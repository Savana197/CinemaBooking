using System;

namespace CinemaBooking.Infrastructure.Identity;

public record JwtToken(string Token, DateTime ExpiresAtUtc);
