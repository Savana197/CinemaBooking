using System;
using System.Net;
using System.Net.Http.Json;
using CinemaBooking.Application.DTO;

namespace CinemaBooking.Tests.IntegrationTests;

public class CinemasControllerIntegrationTest : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CinemasControllerIntegrationTest(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }
    [Fact]
    public async Task PostCinema_ValidRequest_ReturnsCreated()
    {
         //Arrange
        var request = new CinemaAddRequest("Cineplexx", "Beograd", "Bulevar Mihajla Pupina 4");

        //Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/cinemas", request);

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
}
