using HomeApplianceStore.Models;
using HomeApplianceStore.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HomeApplianceStore.Tests;
// Тесты своих алгоритмов сортировки
[TestClass]
public class OwnSortTests
{
    [TestMethod]
    public void SelectionByDate_SortsByDateAscending()
    {
        var sales = new List<Sale>
        {
            TestData.CreateSale(1, new DateTime(2025, 5, 5)),
            TestData.CreateSale(2, new DateTime(2025, 1, 1)),
            TestData.CreateSale(3, new DateTime(2025, 3, 3))
        };
        string expected = "2,3,1";

        List<Sale> actual = OwnSort.SelectionByDate(sales);

        Assert.AreEqual(expected, TestData.Numbers(actual));
    }

    [TestMethod]
    public void SelectionByDate_DoesNotChangeOriginalList()
    {
        var sales = new List<Sale>
        {
            TestData.CreateSale(1, new DateTime(2025, 5, 5)),
            TestData.CreateSale(2, new DateTime(2025, 1, 1))
        };
        string expected = "1,2";

        OwnSort.SelectionByDate(sales);
        string actual = TestData.Numbers(sales);

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void BubbleByBuyerDate_SortsByBuyerThenDate()
    {
        var sales = new List<Sale>
        {
            TestData.CreateSale(1, new DateTime(2025, 1, 5), "Петрова Анна"),
            TestData.CreateSale(2, new DateTime(2025, 1, 10), "Иванов Иван"),
            TestData.CreateSale(3, new DateTime(2025, 1, 1), "Иванов Иван"),
            TestData.CreateSale(4, new DateTime(2025, 2, 1), "Петрова Анна")
        };
        string expected = "3,2,1,4";

        List<Sale> actual = OwnSort.BubbleByBuyerDate(sales);

        Assert.AreEqual(expected, TestData.Numbers(actual));
    }

    [TestMethod]
    public void InsertionByCategoryProductDate_SortsByCategoryProductThenDate()
    {
        var sales = new List<Sale>
        {
            TestData.CreateSale(1, new DateTime(2025, 1, 1), categoryCode: 2, productCode: 3),
            TestData.CreateSale(2, new DateTime(2025, 5, 5), categoryCode: 1, productCode: 1),
            TestData.CreateSale(3, new DateTime(2025, 1, 1), categoryCode: 1, productCode: 1),
            TestData.CreateSale(4, new DateTime(2025, 1, 1), categoryCode: 1, productCode: 2)
        };
        string expected = "3,2,4,1";

        List<Sale> actual = OwnSort.InsertionByCategoryProductDate(sales);

        Assert.AreEqual(expected, TestData.Numbers(actual));
    }
}
