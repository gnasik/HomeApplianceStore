using System;
using System.Linq;
using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Services;
// Тестовые данные: категории, товары, 18 продаж, две учётные записи
public static class SeedData
{
    public static void Fill(DataStore store)
    {
        FillCategories(store);
        FillProducts(store);
        FillSales(store);
        FillAccounts(store);
    }

    private static void FillCategories(DataStore store)
    {
        store.Categories.Add(new Category(1, "Холодильники"));
        store.Categories.Add(new Category(2, "Стиральные машины"));
        store.Categories.Add(new Category(3, "Плиты"));
        store.Categories.Add(new Category(4, "Пылесосы"));
        store.Categories.Add(new Category(5, "Телевизоры"));
    }

    private static void FillProducts(DataStore store)
    {
        store.Products.Add(new Product(1, "Холодильник Indesit", 1));
        store.Products.Add(new Product(2, "Холодильник Atlant", 1));
        store.Products.Add(new Product(3, "Стиральная машина Bosch", 2));
        store.Products.Add(new Product(4, "Стиральная машина Candy", 2));
        store.Products.Add(new Product(5, "Плита Gorenje", 3));
        store.Products.Add(new Product(6, "Плита Hansa", 3));
        store.Products.Add(new Product(7, "Пылесос Dyson", 4));
        store.Products.Add(new Product(8, "Пылесос Philips", 4));
        store.Products.Add(new Product(9, "Телевизор Samsung", 5));
        store.Products.Add(new Product(10, "Телевизор LG", 5));
    }

    private static void FillSales(DataStore store)
    {
        AddSaleRecord(store, 1, new DateTime(2025, 1, 5), 1, 32000, "Иванов Иван Иванович");
        AddSaleRecord(store, 2, new DateTime(2025, 1, 17), 3, 28500, "Петрова Анна Сергеевна", installation: 1500, warranty: 2000, discount: 5);
        AddSaleRecord(store, 3, new DateTime(2025, 2, 2), 9, 54000, "Сидоров Пётр Олегович", warranty: 3000, discount: 10);
        AddSaleRecord(store, 4, new DateTime(2025, 2, 14), 7, 39900, "Петрова Анна Сергеевна");
        AddSaleRecord(store, 5, new DateTime(2025, 3, 3), 5, 21000, "Кузнецова Ольга Игоревна", installation: 2500);
        AddSaleRecord(store, 6, new DateTime(2025, 3, 21), 2, 36000, "Иванов Иван Иванович", warranty: 2500, discount: 3);
        AddSaleRecord(store, 7, new DateTime(2025, 4, 8), 4, 25000, "Смирнов Алексей Васильевич", installation: 1500, warranty: 1500);
        AddSaleRecord(store, 8, new DateTime(2025, 4, 30), 10, 61000, "Попова Мария Андреевна", warranty: 4000, discount: 7);
        AddSaleRecord(store, 9, new DateTime(2025, 5, 12), 8, 15000, "Кузнецова Ольга Игоревна", warranty: 1000);
        AddSaleRecord(store, 10, new DateTime(2025, 5, 27), 6, 19500, "Соколов Дмитрий Павлович", installation: 2000, discount: 5);
        AddSaleRecord(store, 11, new DateTime(2025, 6, 9), 1, 33000, "Смирнов Алексей Васильевич", warranty: 1500);
        AddSaleRecord(store, 12, new DateTime(2025, 7, 1), 9, 48000, "Попова Мария Андреевна", discount: 15);
        AddSaleRecord(store, 13, new DateTime(2025, 7, 19), 3, 29000, "Соколов Дмитрий Павлович", installation: 1500, warranty: 2000);
        AddSaleRecord(store, 14, new DateTime(2025, 8, 23), 7, 42000, "Сидоров Пётр Олегович", warranty: 3500);
        AddSaleRecord(store, 15, new DateTime(2025, 9, 10), 4, 24000, "Петрова Анна Сергеевна");
        AddSaleRecord(store, 16, new DateTime(2025, 10, 2), 10, 57000, "Иванов Иван Иванович", installation: 2500, warranty: 4000, discount: 10);
        AddSaleRecord(store, 17, new DateTime(2025, 11, 15), 5, 23000, "Кузнецова Ольга Игоревна", installation: 2500, discount: 5);
        AddSaleRecord(store, 18, new DateTime(2025, 12, 1), 2, 35000, "Попова Мария Андреевна", warranty: 2500);
    }

   
    private static void AddSaleRecord(DataStore store, int number, DateTime date, int productCode,
        decimal price, string buyer, decimal installation = 0, decimal warranty = 0, decimal discount = 0)
    {
        int categoryCode = store.Products.First(p => p.Code == productCode).CategoryCode;
        store.Sales.Add(new Sale(number, date, categoryCode, productCode,
                                 price, installation, warranty, buyer, discount));
    }

    private static void FillAccounts(DataStore store)
    {
        store.Accounts.Add(new Account("admin", "admin"));
        store.Accounts.Add(new Account("user", "user"));
    }
}