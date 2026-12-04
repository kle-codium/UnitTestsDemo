namespace UnitTestsDemo.API.Orders;

public class OrderService(
    IExchangeRateProvider rates,
    IOrderRepository orders,
    IOrderLog log,
    IOrderPublisher publisher,
    TimeProvider time)
{
    public async Task<Order> PlaceOrder(PlaceOrderRequest request)
    {
        var now = time.GetLocalNow().LocalDateTime;
        var rate = request.Currency == "EUR" ? 1m : await rates.GetRate(request.Currency);

        var total = PricingCalculator.Calculate(request.Lines, request.PromoCode, DateOnly.FromDateTime(now), rate);

        var order = new Order(Guid.NewGuid(), request.Currency, total, now);
        orders.Add(order);
        log.Append(order);
        publisher.Publish(order);

        return order;
    }

    public Order? Get(Guid id) => orders.Get(id);
}
