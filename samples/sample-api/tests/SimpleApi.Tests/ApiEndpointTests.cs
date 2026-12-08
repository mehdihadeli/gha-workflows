using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;
using SimpleApi;
using Xunit;

namespace SimpleApi.Tests;

public sealed class ApiEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ApiEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Should_ReturnOk_When_HealthEndpointRequested()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Should_ReturnHealthyStatus_When_HealthEndpointRequested()
    {
        using var client = _factory.CreateClient();

        var health = await client.GetFromJsonAsync<HealthStatus>("/health");

        health.ShouldNotBeNull();
        health.Status.ShouldBe("Healthy");
    }

    [Fact]
    public async Task Should_ReturnFiveForecasts_When_WeatherForecastRequested()
    {
        using var client = _factory.CreateClient();

        var forecasts = await client.GetFromJsonAsync<WeatherForecast[]>("/weatherforecast");

        forecasts.ShouldNotBeNull();
        forecasts.Length.ShouldBe(5);
    }

    [Fact]
    public async Task Should_ReturnSummaryForEachForecast_When_WeatherForecastRequested()
    {
        using var client = _factory.CreateClient();

        var forecasts = await client.GetFromJsonAsync<WeatherForecast[]>("/weatherforecast");

        forecasts.ShouldNotBeNull();
        forecasts.ShouldAllBe(forecast => !string.IsNullOrWhiteSpace(forecast.Summary));
    }

    [Fact]
    public async Task Should_ReturnFutureDates_When_WeatherForecastRequested()
    {
        using var client = _factory.CreateClient();

        var forecasts = await client.GetFromJsonAsync<WeatherForecast[]>("/weatherforecast");

        forecasts.ShouldNotBeNull();
        var today = DateOnly.FromDateTime(DateTime.Now);
        forecasts.ShouldAllBe(forecast => forecast.Date > today);
    }
}
