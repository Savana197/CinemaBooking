using CinemaBooking.Api.ErrorHandling;
using CinemaBooking.Api.Identity;
using CinemaBooking.Application;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Infrastructure;
using CinemaBooking.Infrastructure.Identity;
using Serilog;
using CinemaBooking.Api.OpenApi;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(config => config.ReadFrom.Configuration(builder.Configuration));

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();

builder.Services.AddApiDocs();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

var app = builder.Build();
await app.Services.SeedAdminAsync();

app.UseSerilogRequestLogging();

app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapOpenApi();
app.MapScalarApiReference(options => options
    .WithTitle("CinemaBooking API")
    .AddPreferredSecuritySchemes("Bearer"));
app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

app.Run();