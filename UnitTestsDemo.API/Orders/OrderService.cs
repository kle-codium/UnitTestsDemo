using System.Text.Json;

namespace UnitTestsDemo.API.Orders;

// Úmyselne netestovateľný štart: biznis logika je pomiešaná s infraštruktúrou.
// Slúži ako východisko pre cvičenia (rozdelenie na testovateľné časti).
public class OrderService
{
    private readonly Dictionary<Guid, Order> _orders = new();

    public async Task<Order> PlaceOrder(PlaceOrderRequest request)
    {
        var subtotal = request.Lines.Sum(l => l.UnitPrice * l.Quantity);

        var discount = 0m;
        if (subtotal >= 1000) discount = 0.10m;
        else if (subtotal >= 500) discount = 0.05m;

        if (request.PromoCode == "SUMMER" && DateTime.Now.Month is >= 6 and <= 8)
            discount += 0.10m;

        var total = subtotal * (1 - discount);

        if (request.Currency != "EUR")
        {
            using var http = new HttpClient();
            var rates = await http.GetFromJsonAsync<RatesResponse>(
                $"https://api.frankfurter.dev/v1/latest?base=EUR&symbols={request.Currency}");
            total *= rates!.Rates[request.Currency];
        }

        var order = new Order(Guid.NewGuid(), request.Currency, Math.Round(total, 2), DateTime.Now);
        _orders[order.Id] = order;

        File.AppendAllText("orders.log",
            $"{order.CreatedAt:O} {order.Id} {order.Total} {order.Currency}{Environment.NewLine}");
        new KafkaPublisher().Publish("order-placed", JsonSerializer.Serialize(order));

        return order;
    }

    public Order? Get(Guid id) => _orders.GetValueOrDefault(id);
}
