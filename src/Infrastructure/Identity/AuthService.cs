using System;
using CinemaBooking.Application.DTO;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Application.ServiceContracts;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;

namespace CinemaBooking.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IValidator<RegisterRequest> _registerValidator;
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;

    public AuthService(UserManager<AppUser> userManager,
        IValidator<RegisterRequest> registerValidator,
        IUnitOfWork unitOfWork, IValidator<LoginRequest> loginValidator,
        IJwtService jwtService)
    {
        _userManager = userManager;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
    }

    public async Task<AuthResponse> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        await _loginValidator.ValidateAndThrowAsync(request, cancellationToken);

        AppUser? user = await _userManager.FindByEmailAsync(request.Email) ?? throw new UnauthorizedException("Invalid email or password");

        bool correctPassword = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!correctPassword) throw new UnauthorizedException("Invalid email or password");

        List<string> roles = (await _userManager.GetRolesAsync(user)).ToList();

        JwtToken token = _jwtService.CreateJwt(user, roles);

        return new AuthResponse(
            Token: token.Token,
            ExpiresAtUtc: token.ExpiresAtUtc,
            UserId: user.Id,
            Email: user.Email!,
            FirstName: user.FirstName,
            LastName: user.LastName,
            Roles: roles
        );


    }

    public async Task<AuthResponse> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        AppUser user = await CreateUser(request, "Visitor", cancellationToken);
        return await CreateAuthResponse(user);
    }

    public async Task RegisterWorker(RegisterRequest request, CancellationToken cancellationToken)
    {
        await CreateUser(request, "Worker", cancellationToken);
    }

    private async Task<AppUser> CreateUser(RegisterRequest request, string role, CancellationToken cancellationToken)
    {
        await _registerValidator.ValidateAndThrowAsync(request, cancellationToken);

        AppUser? existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null) throw new ConflictException($"User with email={request.Email} already exists");

        AppUser user = new()
        {
            Email = request.Email,
            UserName = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            IdentityResult userResult = await _userManager.CreateAsync(user, request.Password);
            if (!userResult.Succeeded)
            {
                var failures = userResult.Errors.Select(e => new ValidationFailure(
                    propertyName: e.Code.StartsWith("Password") ? nameof(request.Password) : nameof(request.Email),
                    errorMessage: e.Description
                ));
                throw new ValidationException(failures);
            }

            IdentityResult roleResult = await _userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded) throw new InvalidOperationException("Role couldn't be assigned to user");
        }, cancellationToken);

        return user;
    }

    private async Task<AuthResponse> CreateAuthResponse(AppUser user)
    {
        List<string> roles = (await _userManager.GetRolesAsync(user)).ToList();
        JwtToken token = _jwtService.CreateJwt(user, roles);

        return new AuthResponse(
            Token: token.Token,
            ExpiresAtUtc: token.ExpiresAtUtc,
            UserId: user.Id,
            Email: user.Email!,
            FirstName: user.FirstName,
            LastName: user.LastName,
            Roles: roles
        );
    }

}
