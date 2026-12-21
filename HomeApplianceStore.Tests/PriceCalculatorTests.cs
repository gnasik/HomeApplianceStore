using HomeApplianceStore.Models;
using HomeApplianceStore.Services;

namespace HomeApplianceStore.Tests;
// Тесты расчёта итоговой стоимости
[TestClass]
public class PriceCalculatorTests
{
    [TestMethod]
    public void CalculateTotal_OnlyPrice_ReturnsPrice()
    {
        Sale sale = TestData.CreateSale(price: 1000m);
        decimal expected = 1000m;

        decimal actual = PriceCalculator.CalculateTotal(sale);

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void CalculateTotal_WithInstallationAndWarranty_ReturnsSum()
    {
        Sale sale = TestData.CreateSale(price: 1000m, installation: 200m, warranty: 100m);
        decimal expected = 1300m;

        decimal actual = PriceCalculator.CalculateTotal(sale);

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void CalculateTotal_Discount10Percent_ReturnsNinetyPercent()
    {
        Sale sale = TestData.CreateSale(price: 1000m, discount: 10m);
        decimal expected = 900m;

        decimal actual = PriceCalculator.CalculateTotal(sale);

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void CalculateTotal_Discount100Percent_ReturnsZero()
    {
        Sale sale = TestData.CreateSale(price: 1000m, discount: 100m);
        decimal expected = 0m;

        decimal actual = PriceCalculator.CalculateTotal(sale);

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void CalculateTotal_RoundingToKopecks_ReturnsRoundedValue()
    {
        Sale sale = TestData.CreateSale(price: 99.99m, discount: 33m);
        decimal expected = 66.99m;

        decimal actual = PriceCalculator.CalculateTotal(sale);

        Assert.AreEqual(expected, actual);
    }
}
