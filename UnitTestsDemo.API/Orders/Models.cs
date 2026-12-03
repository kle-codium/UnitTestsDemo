namespace UnitTestsDemo.API.Orders;

public record OrderLine(string Sku, decimal UnitPrice, int Quantity);

public record PlaceOrderRequest(List<OrderLine> Lines, string Currency = "EUR", string? PromoCode = null);

public record Order(Guid Id, string Currency, decimal Total, DateTime CreatedAt);

public record RatesResponse(Dictionary<string, decimal> Rates);
