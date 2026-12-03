using UnitTestsDemo.API.Orders;

namespace UnitTestsDemo.Tests;

public class PricingCalculatorTests
{
    private static readonly DateOnly December = new(2026, 12, 1);
    private static readonly DateOnly July = new(2026, 7, 15);

    private static OrderLine[] OneLine(decimal unitPrice, int quantity = 1) => [new("A-1", unitPrice, quantity)];

    [Fact]
    public void Calculate_MultipleLines_SumsPriceTimesQuantity()
    {
        OrderLine[] lines = [new("A-1", 10m, 3), new("B-2", 5m, 2)];

        var total = PricingCalculator.Calculate(lines, null, December);

        Assert.Equal(40m, total);
    }

    [Theory]
    [InlineData(100, 100)]
    [InlineData(499.99, 499.99)]
    [InlineData(500, 475)]
    [InlineData(999.99, 949.99)]
    [InlineData(1000, 900)]
    public void Calculate_Subtotal_AppliesVolumeDiscount(decimal subtotal, decimal expectedTotal)
    {
        var total = PricingCalculator.Calculate(OneLine(subtotal), null, December);

        Assert.Equal(expectedTotal, total);
    }

    [Theory]
    [InlineData(2026, 5, 31, 100)]
    [InlineData(2026, 6, 1, 90)]
    [InlineData(2026, 8, 31, 90)]
    [InlineData(2026, 9, 1, 100)]
    public void Calculate_SummerPromo_AppliesOnlyFromJuneToAugust(int year, int month, int day, decimal expectedTotal)
    {
        var total = PricingCalculator.Calculate(OneLine(100), "SUMMER", new DateOnly(year, month, day));

        Assert.Equal(expectedTotal, total);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("WINTER")]
    public void Calculate_NoOrUnknownPromoCode_GivesNoPromoDiscount(string? promoCode)
    {
        var total = PricingCalculator.Calculate(OneLine(100), promoCode, July);

        Assert.Equal(100m, total);
    }

    // Tiket: zákazník s objednávkou 1000 EUR a promo kódom dostal zľavu 20 %, maximum je 15 %.
    [Fact]
    public void Calculate_TierAndSummerPromo_DiscountIsCappedAt15Percent()
    {
        var total = PricingCalculator.Calculate(OneLine(1000), "SUMMER", July);

        Assert.Equal(850m, total);
    }

    // Tiket: celková cena 10,005 EUR sa zobrazila ako 10,00, má byť 10,01.
    [Fact]
    public void Calculate_TotalEndingWithHalfCent_RoundsUp()
    {
        var total = PricingCalculator.Calculate(OneLine(10.005m), null, December);

        Assert.Equal(10.01m, total);
    }

    // Tiket: objednávka s množstvom -1 znížila celkovú cenu. Množstvo musí byť kladné.
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Calculate_NonPositiveQuantity_Throws(int quantity)
    {
        Assert.Throws<ArgumentException>(() => PricingCalculator.Calculate(OneLine(100, quantity), null, December));
    }

    [Fact]
    public void Calculate_ExchangeRate_ConvertsTheDiscountedTotal()
    {
        // 500 EUR -> 5 % discount -> 475 EUR -> kurz 2 -> 950
        var total = PricingCalculator.Calculate(OneLine(500), null, December, exchangeRate: 2m);

        Assert.Equal(950m, total);
    }
}
