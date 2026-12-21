using HomeApplianceStore.Models;
using HomeApplianceStore.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HomeApplianceStore.Tests;
// Тесты своих методов поиска
[TestClass]
public class OwnSearchTests
{
    [TestMethod]
    public void LinearByBuyer_PartOfName_ReturnsMatches()
    {
        var store = TestData.CreateStore();
        string expected = "1,4";

        List<Sale> actual = OwnSearch.LinearByBuyer(store.Sales, "иванов");

        Assert.AreEqual(expected, TestData.Numbers(actual));
    }

    [TestMethod]
    public void BinaryByNumber_ExistingNumber_ReturnsSale()
    {
        var store = TestData.CreateStore();
        int expected = 4;

        Sale? actual = OwnSearch.BinaryByNumber(store.Sales, 4);

        Assert.IsNotNull(actual);
        Assert.AreEqual(expected, actual.Number);
    }

    [TestMethod]
    public void BinaryByNumber_MissingNumber_ReturnsNull()
    {
        var store = TestData.CreateStore();

        Sale? actual = OwnSearch.BinaryByNumber(store.Sales, 10);

        Assert.IsNull(actual);
    }
}