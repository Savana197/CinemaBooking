using System.Net.Http.Headers;
using System.Net.Http.Json;
using CinemaBooking.Application.DTO;
using CinemaBooking.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MsSql;

namespace CinemaBooking.Tests.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _db =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public const string AdminEmail = "admin@test.com";
    public const string AdminPassword = "Admin123!";
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Default", _db.GetConnectionString());
        builder.UseSetting("Admin:Email", AdminEmail);
        builder.UseSetting("Admin:Password", AdminPassword);
        builder.UseSetting("Jwt:Key", "test-key-that-is-at-least-32-bytes-long");
    }
    public async Task<HttpClient> CreateAdminClientAsync()
    {
        HttpClient client = CreateClient();

        var request = new LoginRequest(AdminEmail, AdminPassword);
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/auth/login", request);
        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>()
            ?? throw new InvalidOperationException("Admin login failed");

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
        return client;
    }
    public async Task<HttpClient> CreateVisitorClientAsync(string email)
    {
        HttpClient client = CreateClient();

        var request = new RegisterRequest(email, "Visitor123!", "Visitor123!", "Test", "Visitor");
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/auth/register", request);
        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>()
            ?? throw new InvalidOperationException("Visitor registration failed");

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
        return client;
    }
    public async Task<HttpClient> CreateWorkerClientAsync(string email)
    {
        HttpClient admin = await CreateAdminClientAsync();
        var request = new RegisterRequest(email, "Worker123!", "Worker123!", "Test", "Worker");
        (await admin.PostAsJsonAsync("/api/auth/workers", request)).EnsureSuccessStatusCode();

        HttpClient client = CreateClient();
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "Worker123!"));
        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>()
            ?? throw new InvalidOperationException("Worker login failed");

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
        return client;
    }

    public async Task InitializeAsync()
    {
        await _db.StartAsync();

        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _db.DisposeAsync();
    }
}
