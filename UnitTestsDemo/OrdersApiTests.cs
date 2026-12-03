using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using UnitTestsDemo.API.Orders;

namespace UnitTestsDemo.Tests;

// Integračný test: beží skutočný HTTP pipeline (routing, serializácia, DI), ale vonkajší svet
// (kurzy, súbor, Kafka) je nahradený. Overuje, že časti spolu fungujú, nie biznis pravidlá.
public class OrdersApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public OrdersApiTests(WebApplicationFactory<Program> factory)
    {
        var rates = Substitute.For<IExchangeRateProvider>();
        rates.GetRate("USD").Returns(2m);

        _client = factory.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
        {
            services.AddSingleton(rates);
            services.AddSingleton(Substitute.For<IOrderLog>());
            services.AddSingleton(Substitute.For<IOrderPublisher>());
        })).CreateClient();
    }

    [Fact]
    public async Task PostOrder_ThenGet_ReturnsTheStoredOrder()
    {
        var request = new PlaceOrderRequest([new OrderLine("A-1", 500, 1)], "USD");

        var ct = TestContext.Current.CancellationToken;

        var created = await _client.PostAsJsonAsync("/orders", request, ct);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var order = await created.Content.ReadFromJsonAsync<Order>(ct);
        Assert.Equal(950m, order!.Total);

        var fetched = await _client.GetFromJsonAsync<Order>($"/orders/{order.Id}", ct);
        Assert.Equal(order, fetched);
    }

    [Fact]
    public async Task GetOrder_UnknownId_Returns404()
    {
        var response = await _client.GetAsync($"/orders/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
