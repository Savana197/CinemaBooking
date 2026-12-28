using System.Net;
using System.Net.Http.Json;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Tests.IntegrationTests;

public class CinemasControllerIntegrationTest : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public CinemasControllerIntegrationTest(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task PostCinema_ValidRequest_ReturnsCreated()
    {
        //Arrange
        HttpClient client = await _factory.CreateAdminClientAsync();
        var request = new CinemaAddRequest("Cineplexx", "Beograd", "Bulevar Mihajla Pupina 4");

        //Act
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/cinemas", request);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var created = await response.Content.ReadFromJsonAsync<CinemaResponse>();
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal(request.Name, created.Name);
        Assert.Equal(request.City, created.City);
        Assert.Equal(request.Address, created.Address);
    }

    [Fact]
    public async Task PostCinema_WithoutToken_ReturnsUnauthorized()
    {
        //Arrange
        HttpClient client = _factory.CreateClient();
        var request = new CinemaAddRequest("Cinema City", "Novi Sad", "Bulevar Oslobodjenja 1");

        //Act
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/cinemas", request);

        //Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}