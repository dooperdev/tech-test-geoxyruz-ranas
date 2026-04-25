using Application.Interfaces;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text.Json;
using UT.Helpers;
using Xunit;

namespace UT.Integration
{
    public class BrewCoffeeEndpointTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public BrewCoffeeEndpointTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Get_NormalCall_Returns200WithJson()
        {
            var client = CreateClient();

            var response = await client.GetAsync("/brew-coffee");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        }

        [Fact]
        public async Task Get_NormalCall_ResponseBodyHasMessageAndPrepared()
        {
            var client = CreateClient();

            var response = await client.GetAsync("/brew-coffee");
            var body = await ParseBodyAsync(response);

            Assert.Equal("Your piping hot coffee is ready", body.GetProperty("message").GetString());
            var prepared = body.GetProperty("prepared").GetString();
            Assert.NotNull(prepared);
            Assert.True(DateTimeOffset.TryParse(prepared, out _), $"'{prepared}' is not a valid ISO-8601 date");
        }

        [Fact]
        public async Task Get_FifthCall_Returns503WithEmptyBody()
        {
            var client = CreateClientWithCounter(startAt: 4);

            var response = await client.GetAsync("/brew-coffee");

            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
            Assert.Equal(0, response.Content.Headers.ContentLength ?? (await response.Content.ReadAsStringAsync()).Length);
        }

        [Fact]
        public async Task Get_TenthCall_Returns503WithEmptyBody()
        {
            var client = CreateClientWithCounter(startAt: 9);

            var response = await client.GetAsync("/brew-coffee");

            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        }

        [Fact]
        public async Task Get_SixthCall_Returns200AfterFifthWas503()
        {
            var client = CreateClientWithCounter(startAt: 4);

            var fifth = await client.GetAsync("/brew-coffee");
            var sixth = await client.GetAsync("/brew-coffee");

            Assert.Equal(HttpStatusCode.ServiceUnavailable, fifth.StatusCode);
            Assert.Equal(HttpStatusCode.OK, sixth.StatusCode);
        }

        [Fact]
        public async Task Get_OnAprilFirst_Returns418WithEmptyBody()
        {
            var client = CreateClientWithDate(new DateTimeOffset(2024, 4, 1, 12, 0, 0, TimeSpan.Zero));

            var response = await client.GetAsync("/brew-coffee");

            Assert.Equal((HttpStatusCode)418, response.StatusCode);
            Assert.Equal(0, response.Content.Headers.ContentLength ?? (await response.Content.ReadAsStringAsync()).Length);
        }

        [Fact]
        public async Task Get_OnAprilFirst_EvenFifthCallReturns418()
        {
            var client = CreateClientWithDateAndCounter(
                new DateTimeOffset(2024, 4, 1, 12, 0, 0, TimeSpan.Zero),
                startAt: 4);

            var response = await client.GetAsync("/brew-coffee");

            Assert.Equal((HttpStatusCode)418, response.StatusCode);
        }

        [Fact]
        public async Task Get_PreparedTimestamp_IsIso8601Formatted()
        {
            var fixedTime = new DateTimeOffset(2024, 6, 15, 10, 30, 0, TimeSpan.FromHours(9));
            var client = CreateClientWithDate(fixedTime);

            var response = await client.GetAsync("/brew-coffee");
            var body = await ParseBodyAsync(response);

            var prepared = body.GetProperty("prepared").GetString()!;
            Assert.Equal("2024-06-15T10:30:00+09:00", prepared);
        }

        [Fact]
        public async Task Get_ConsecutiveNormalCalls_AllReturn200()
        {
            var client = CreateClient();

            for (var i = 0; i < 4; i++)
            {
                var response = await client.GetAsync("/brew-coffee");
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }

        private HttpClient CreateClient() =>
            _factory.WithWebHostBuilder(_ => { }).CreateClient();

        private HttpClient CreateClientWithCounter(int startAt)
        {
            var counter = new FakeCoffeeCallCounter(startAt);
            return _factory.WithWebHostBuilder(b =>
                b.ConfigureServices(s =>
                {
                    s.AddSingleton<ICallCoffeeCounter>(counter);
                }))
                .CreateClient();
        }

        private HttpClient CreateClientWithDate(DateTimeOffset date)
        {
            var tp = new FakeTimeProvider(date);
            return _factory.WithWebHostBuilder(b =>
                b.ConfigureServices(s =>
                {
                    s.AddSingleton<TimeProvider>(tp);
                }))
                .CreateClient();
        }

        private HttpClient CreateClientWithDateAndCounter(DateTimeOffset date, int startAt)
        {
            var tp = new FakeTimeProvider(date);
            var counter = new FakeCoffeeCallCounter(startAt);
            return _factory.WithWebHostBuilder(b =>
                b.ConfigureServices(s =>
                {
                    s.AddSingleton<TimeProvider>(tp);
                    s.AddSingleton<ICallCoffeeCounter>(counter);
                }))
                .CreateClient();
        }

        private static async Task<JsonElement> ParseBodyAsync(HttpResponseMessage response)
        {
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<JsonElement>(json);
        }
    }
}
