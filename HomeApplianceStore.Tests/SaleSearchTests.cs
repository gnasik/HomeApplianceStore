using HomeApplianceStore.Models;
using HomeApplianceStore.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HomeApplianceStore.Tests;
// Тесты поиска продаж по нескольким параметрам
[TestClass]
public class SaleSearchTests
{
    [TestMethod]
    public void Find_NoParameters_ReturnsAllSales()
    {
        var store = TestData.CreateStore();
        var criteria = new SearchCriteria();
        int expected = 5;

        List<Sale> actual = SaleSearch.Find(store, criteria);

        Assert.AreEqual(expected, actual.Count);
    }

    [TestMethod]
    public void Find_DatePeriod_IncludesBothBorders()
    {
        var store = TestData.CreateStore();
        var criteria = new SearchCriteria(dateFrom: new DateTime(2025, 3, 1), dateTo: new DateTime(2025, 5, 31));
        string expected = "3,4";

        List<Sale> actual = SaleSearch.Find(store, criteria);

        Assert.AreEqual(expected, TestData.Numbers(actual));
    }

    [TestMethod]
    public void Find_OnlyDateFrom_ReturnsFromStartToEnd()
    {
        var store = TestData.CreateStore();
        var criteria = new SearchCriteria(dateFrom: new DateTime(2025, 2, 15));
        string expected = "2,3,4,5";

        List<Sale> actual = SaleSearch.Find(store, criteria);

        Assert.AreEqual(expected, TestData.Numbers(actual));
    }

    [TestMethod]
    public void Find_BuyerPartInUpperCase_FindsIgnoringCase()
    {
        var store = TestData.CreateStore();
        var criteria = new SearchCriteria(buyerPart: "ПЕТРОВА");
        string expected = "2,5";

        List<Sale> actual = SaleSearch.Find(store, criteria);

        Assert.AreEqual(expected, TestData.Numbers(actual));
    }

    [TestMethod]
    public void Find_CategoryCode_ReturnsSalesOfCategory()
    {
        var store = TestData.CreateStore();
        var criteria = new SearchCriteria(categoryCode: 1);
        string expected = "1,4";

        List<Sale> actual = SaleSearch.Find(store, criteria);

        Assert.AreEqual(expected, TestData.Numbers(actual));
    }

    [TestMethod]
    public void Find_ProductPartInLowerCase_FindsIgnoringCase()
    {
        var store = TestData.CreateStore();
        var criteria = new SearchCriteria(productPart: "холодильник");
        string expected = "1,4";

        List<Sale> actual = SaleSearch.Find(store, criteria);

        Assert.AreEqual(expected, TestData.Numbers(actual));
    }

    [TestMethod]
    public void Find_CategoryAndBuyerWithoutMatch_ReturnsEmpty()
    {
        var store = TestData.CreateStore();
        var criteria = new SearchCriteria(buyerPart: "Петрова", categoryCode: 1);
        int expected = 0;

        List<Sale> actual = SaleSearch.Find(store, criteria);

        Assert.AreEqual(expected, actual.Count);
    }
}
