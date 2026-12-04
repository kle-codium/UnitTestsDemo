using System.Net.Http.Json;
using UnitTestsDemo.API.Orders;

namespace UnitTestsDemo.Tests;

// Riešenie lekcie 2: tri testy, ktoré sa pokúšajú otestovať netestovateľný OrderService.
// Nie sú to unit testy. Každý z nich ukazuje jeden problém, ktorý rieši lekcia 3.
public class OrderServiceTests
{
    private static PlaceOrderRequest Request(decimal unitPrice, string currency = "EUR", string? promoCode = null) =>
        new([new OrderLine("A-1", unitPrice, 1)], currency, promoCode);

    // Prejde. Ale pri každom spustení zapíše riadok do orders.log v pracovnom adresári
    // a vypíše „správu do Kafky“ do konzoly. Vedľajšie účinky sa naozaj stanú.
    [Fact]
    public async Task PlaceOrder_EurOrder_Applies5PercentDiscount()
    {
        var order = await new OrderService().PlaceOrder(Request(500));

        Assert.Equal(475m, order.Total);
    }

    // Kurz nevieme nastaviť, tak si ho test musí zistiť sám, z toho istého externého API.
    // Test teda kopíruje kód, potrebuje internet a padne, keď API nie je dostupné.
    // Ak sa kurz zmení medzi dvoma volaniami, výsledok nesedí.
    [Fact]
    public async Task PlaceOrder_UsdOrder_ConvertsWithCurrentRate()
    {
        using var http = new HttpClient();
        var rates = await http.GetFromJsonAsync<RatesResponse>(
            "https://api.frankfurter.dev/v1/latest?base=EUR&symbols=USD");
        var expected = Math.Round(475m * rates!.Rates["USD"], 2);

        var order = await new OrderService().PlaceOrder(Request(500, "USD"));

        Assert.Equal(expected, order.Total);
    }

    // Prejde len v júni až auguste. V ostatných mesiacoch zlyhá, hoci kód je správny:
    // OrderService číta DateTime.Now a test dátum nijako neovplyvní.
    [Fact]
    public async Task PlaceOrder_SummerPromo_Applies10PercentDiscount()
    {
        var order = await new OrderService().PlaceOrder(Request(100, promoCode: "SUMMER"));

        Assert.Equal(90m, order.Total);
    }
}
