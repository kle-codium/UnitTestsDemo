using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using UnitTestsDemo.API.Orders;

namespace UnitTestsDemo.Tests;

// Pozor: na otestovanie jednej metódy potrebujeme päť závislostí. Skutočné sú len repozitár
// (jednoduchá implementácia v pamäti) a čas (FakeTimeProvider), ostatné sú NSubstitute.
// Keď treba veľa mockov, je to signál, že trieda robí veľa vecí.
public class OrderServiceTests
{
    private readonly IExchangeRateProvider _rates = Substitute.For<IExchangeRateProvider>();
    private readonly IOrderLog _log = Substitute.For<IOrderLog>();
    private readonly IOrderPublisher _publisher = Substitute.For<IOrderPublisher>();
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero));
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _service = new OrderService(_rates, new InMemoryOrderRepository(), _log, _publisher, _time);
    }

    private static PlaceOrderRequest Request(decimal unitPrice, string currency = "EUR", string? promoCode = null) =>
        new([new OrderLine("A-1", unitPrice, 1)], currency, promoCode);

    [Fact]
    public async Task PlaceOrder_EurOrder_StoresOrderWithCalculatedTotalAndDoesNotAskForRate()
    {
        var order = await _service.PlaceOrder(Request(500));

        Assert.Equal(475m, order.Total);
        Assert.Equal(order, _service.Get(order.Id));
        await _rates.DidNotReceive().GetRate(Arg.Any<string>());
    }

    [Fact]
    public async Task PlaceOrder_ForeignCurrency_ConvertsWithRateFromProvider()
    {
        _rates.GetRate("USD").Returns(2m);

        var order = await _service.PlaceOrder(Request(500, "USD"));

        Assert.Equal("USD", order.Currency);
        Assert.Equal(950m, order.Total);
    }

    [Fact]
    public async Task PlaceOrder_SummerPromoInJuly_UsesDateFromTimeProvider()
    {
        _time.SetUtcNow(new DateTimeOffset(2027, 7, 15, 10, 0, 0, TimeSpan.Zero));

        var order = await _service.PlaceOrder(Request(100, promoCode: "SUMMER"));

        Assert.Equal(90m, order.Total);
    }

    [Fact]
    public async Task PlaceOrder_Always_LogsAndPublishesTheStoredOrder()
    {
        var order = await _service.PlaceOrder(Request(100));

        _log.Received(1).Append(order);
        _publisher.Received(1).Publish(order);
    }
}
