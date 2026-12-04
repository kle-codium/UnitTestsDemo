using System.Text.Json;

namespace UnitTestsDemo.API.Orders;

public class FrankfurterExchangeRateProvider(HttpClient http) : IExchangeRateProvider
{
    public async Task<decimal> GetRate(string currency)
    {
        var rates = await http.GetFromJsonAsync<RatesResponse>(
            $"https://api.frankfurter.dev/v1/latest?base=EUR&symbols={currency}");
        return rates!.Rates[currency];
    }
}

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<Guid, Order> _orders = new();

    public void Add(Order order) => _orders[order.Id] = order;

    public Order? Get(Guid id) => _orders.GetValueOrDefault(id);
}

public class FileOrderLog : IOrderLog
{
    public void Append(Order order) =>
        File.AppendAllText("orders.log",
            $"{order.CreatedAt:O} {order.Id} {order.Total} {order.Currency}{Environment.NewLine}");
}

// Zastupuje skutočného Kafka klienta. Pre demo iba vypíše správu do konzoly.
public class KafkaOrderPublisher : IOrderPublisher
{
    public void Publish(Order order) =>
        Console.WriteLine($"[Kafka:order-placed] {JsonSerializer.Serialize(order)}");
}
