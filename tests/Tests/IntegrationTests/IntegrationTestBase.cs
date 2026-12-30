using System.Net.Http.Json;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Tests.IntegrationTests;

public abstract class IntegrationTestBase : IClassFixture<CustomWebApplicationFactory>
{
    protected readonly CustomWebApplicationFactory _factory;

    protected IntegrationTestBase(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    protected static async Task<string> GetSeatStatusAsync(HttpClient client, int screeningId, int seatId)
    {
        var map = await client.GetFromJsonAsync<ScreeningSeatsResponse>($"/api/screenings/{screeningId}/seats")
            ?? throw new InvalidOperationException("Seat map is empty");
        return map.ScreeningSeats.Single(s => s.SeatId == seatId).Status;
    }
    protected async Task<(int ScreeningId, List<int> SeatIds)> CreateScreeningAsync()
    {
        HttpClient admin = await _factory.CreateAdminClientAsync();
        // Tests in this class share one database, so names have to be unique
        string suffix = Guid.NewGuid().ToString("N")[..8];

        var cinema = await PostAsync<CinemaResponse>(admin, "/api/cinemas",
            new CinemaAddRequest($"Cinema {suffix}", "Beograd", $"Adresa {suffix}"));

        var hall = await PostAsync<HallResponse>(admin, "/api/halls",
            new HallAddRequest(cinema.Id, "Sala 1", 1, 12, [["STANDARD", "STANDARD", "STANDARD"]]));

        var movie = await PostAsync<MovieResponse>(admin, "/api/movies",
            new MovieAddRequest($"Movie {suffix}", null, 120, null, null, null));

        var screening = await PostAsync<ScreeningResponse>(admin, "/api/screenings",
            new ScreeningAddRequest(movie.Id, hall.Id, DateTime.UtcNow.AddDays(1), 500m));

        return (screening.Id, hall.Seats.Select(s => s.Id).ToList());
    }

    protected static async Task<T> PostAsync<T>(HttpClient client, string url, object request)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync(url, request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new InvalidOperationException($"Empty response from {url}");
    }

}