namespace UnitTestsDemo.API.Orders;

// Čistá biznis logika: žiadne závislosti, čas aj kurz dostane ako vstup.
public static class PricingCalculator
{
    public static decimal Calculate(
        IReadOnlyCollection<OrderLine> lines, string? promoCode, DateOnly today, decimal exchangeRate = 1m)
    {
        if (lines.Any(l => l.Quantity <= 0))
            throw new ArgumentException("Quantity must be positive.", nameof(lines));

        var subtotal = lines.Sum(l => l.UnitPrice * l.Quantity);

        var discount = 0m;
        if (subtotal >= 1000) discount = 0.10m;
        else if (subtotal >= 500) discount = 0.05m;

        if (promoCode == "SUMMER" && today.Month is >= 6 and <= 8)
            discount += 0.10m;

        discount = Math.Min(discount, 0.15m);

        return Math.Round(subtotal * (1 - discount) * exchangeRate, 2, MidpointRounding.AwayFromZero);
    }
}
