using CinemaBooking.Api.ErrorHandling;
using CinemaBooking.Api.Identity;
using CinemaBooking.Application;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Infrastructure;
using CinemaBooking.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

var app = builder.Build();
await app.Services.SeedAdminAsync();

app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();