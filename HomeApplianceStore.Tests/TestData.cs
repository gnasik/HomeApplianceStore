using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Tests;
// Общие тестовые данные
public static class TestData
{
    public static Sale CreateSale(int number = 1, DateTime? date = null, string buyer = "Иванов Иван Иванович",
                                  int categoryCode = 1, int productCode = 1, decimal price = 1000m,
                                  decimal installation = 0m, decimal warranty = 0m, decimal discount = 0m)
    {
        return new Sale(number, date ?? new DateTime(2025, 1, 1), categoryCode, productCode,
                        price, installation, warranty, buyer, discount);
    }

    // Магазин с 5 продажами и несколькими товарами
    public static DataStore CreateStore()
    {
        DataStore store = new DataStore();

        store.Products.Add(new Product(1, "Холодильник Indesit", 1));
        store.Products.Add(new Product(2, "Холодильник Atlant", 1));
        store.Products.Add(new Product(3, "Стиральная машина Bosch", 2));
        store.Products.Add(new Product(7, "Пылесос Dyson", 4));
        store.Products.Add(new Product(9, "Телевизор Samsung", 5));

        store.Sales.Add(CreateSale(1, new DateTime(2025, 1, 10), "Иванов Иван Иванович", 1, 1));
        store.Sales.Add(CreateSale(2, new DateTime(2025, 2, 15), "Петрова Анна Сергеевна", 2, 3));
        store.Sales.Add(CreateSale(3, new DateTime(2025, 3, 1), "Сидоров Пётр Олегович", 5, 9));
        store.Sales.Add(CreateSale(4, new DateTime(2025, 5, 31), "Иванов Иван Иванович", 1, 2));
        store.Sales.Add(CreateSale(5, new DateTime(2025, 6, 1), "Петрова Анна Сергеевна", 4, 7));

        return store;
    }

    public static string Numbers(List<Sale> sales)
    {
        return string.Join(",", sales.Select(sale => sale.Number));
    }
}
