using NSubstitute;
using UnitTestsDemo.API.Orders;

namespace UnitTestsDemo.Tests.Part4;

// Opravené verzie šiestich testov. Čo bolo na ktorom zlé, je v odpovediach v aplikácii.
public class PricingReviewTests
{
    private static OrderLine[] OneLine(decimal unitPrice) => [new("A-1", unitPrice, 1)];

    // Bolo: total < 600. Teraz konkrétna hodnota, takže zachytí aj zlú výšku zľavy.
    [Fact]
    public void Calculate_Subtotal600_Applies5PercentDiscount()
    {
        var total = PricingCalculator.Calculate(OneLine(600), null, new DateOnly(2026, 12, 1));

        Assert.Equal(570m, total);
    }

    // Bolo: DateTime.Now a if v teste. Teraz pevné dátumy, obe vetvy sa overia pri každom spustení.
    [Theory]
    [InlineData(7, 90)]
    [InlineData(12, 100)]
    public void Calculate_SummerPromo_AppliesOnlyInSummer(int month, decimal expectedTotal)
    {
        var total = PricingCalculator.Calculate(OneLine(100), "SUMMER", new DateOnly(2026, month, 15));

        Assert.Equal(expectedTotal, total);
    }

    // Bolo: očakávaná hodnota počítaná tým istým vzorcom ako v kóde. Teraz pevné hodnoty.
    [Theory]
    [InlineData(100, 100)]
    [InlineData(600, 570)]
    [InlineData(1200, 1080)]
    public void Calculate_Subtotal_AppliesVolumeDiscount(decimal subtotal, decimal expectedTotal)
    {
        var total = PricingCalculator.Calculate(OneLine(subtotal), null, new DateOnly(2026, 12, 1));

        Assert.Equal(expectedTotal, total);
    }

    // Bolo: overenie, že nevznikla výnimka. Teraz overuje výsledok.
    [Fact]
    public void Calculate_SummerPromoInJuly_Returns90()
    {
        var total = PricingCalculator.Calculate(OneLine(100), "SUMMER", new DateOnly(2026, 7, 1));

        Assert.Equal(90m, total);
    }

    // Test Calculate_Order_ReturnsDecimal je zmazaný: typ výsledku zaručuje kompilátor, test nemohol zlyhať.
}

public class OrderReviewTests
{
    // Bolo: štyri mocky a overenie volaní cez Arg.Any, cena sa nekontrolovala.
    // Teraz skutočný repozitár v pamäti a overenie výsledku.
    [Fact]
    public async Task PlaceOrder_EurOrder_StoresOrderWithDiscountedTotal()
    {
        var orders = new InMemoryOrderRepository();
        var service = new OrderService(
            Substitute.For<IExchangeRateProvider>(), orders, Substitute.For<IOrderLog>(),
            Substitute.For<IOrderPublisher>(), TimeProvider.System);

        var order = await service.PlaceOrder(new PlaceOrderRequest([new OrderLine("A-1", 500, 1)]));

        Assert.Equal(475m, order.Total);
        Assert.Equal(order, orders.Get(order.Id));
    }
}
