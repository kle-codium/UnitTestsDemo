using NSubstitute;
using UnitTestsDemo.API.Orders;

namespace UnitTestsDemo.Tests.Part4;

public class PricingReviewTests
{
    private static OrderLine[] OneLine(decimal unitPrice) => [new("A-1", unitPrice, 1)];

    [Fact]
    public void Calculate_LargeOrder_GetsDiscount()
    {
        var total = PricingCalculator.Calculate(OneLine(600), null, new DateOnly(2026, 12, 1));

        Assert.True(total < 600);
    }

    [Fact]
    public void Calculate_SummerPromo_AppliesPromoDiscount()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);

        var total = PricingCalculator.Calculate(OneLine(100), "SUMMER", today);

        if (today.Month is >= 6 and <= 8)
            Assert.Equal(90m, total);
        else
            Assert.Equal(100m, total);
    }

    [Theory]
    [InlineData(100)]
    [InlineData(600)]
    [InlineData(1200)]
    public void Calculate_Subtotal_MatchesExpectedFormula(decimal subtotal)
    {
        var expected = subtotal >= 1000 ? subtotal * 0.90m : subtotal >= 500 ? subtotal * 0.95m : subtotal;

        var total = PricingCalculator.Calculate(OneLine(subtotal), null, new DateOnly(2026, 12, 1));

        Assert.Equal(expected, total);
    }

    [Fact]
    public void Calculate_ValidOrder_DoesNotThrow()
    {
        var exception = Record.Exception(() =>
            PricingCalculator.Calculate(OneLine(100), "SUMMER", new DateOnly(2026, 7, 1)));

        Assert.Null(exception);
    }

    [Fact]
    public void Calculate_Order_ReturnsDecimal()
    {
        var total = PricingCalculator.Calculate(OneLine(100), null, new DateOnly(2026, 12, 1));

        Assert.IsType<decimal>(total);
    }
}

public class OrderReviewTests
{
    [Fact]
    public async Task PlaceOrder_EurOrder_CallsAllCollaborators()
    {
        var rates = Substitute.For<IExchangeRateProvider>();
        var orders = Substitute.For<IOrderRepository>();
        var log = Substitute.For<IOrderLog>();
        var publisher = Substitute.For<IOrderPublisher>();
        var service = new OrderService(rates, orders, log, publisher, TimeProvider.System);

        await service.PlaceOrder(new PlaceOrderRequest([new OrderLine("A-1", 500, 1)]));

        orders.Received(1).Add(Arg.Any<Order>());
        log.Received(1).Append(Arg.Any<Order>());
        publisher.Received(1).Publish(Arg.Any<Order>());
        await rates.DidNotReceive().GetRate(Arg.Any<string>());
    }
}
