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
        store.Categories.Add(new Category { Code = 1, Name = "Холодильники" });
        store.Categories.Add(new Category { Code = 2, Name = "Стиральные машины" });
        store.Categories.Add(new Category { Code = 3, Name = "Плиты" });
        store.Categories.Add(new Category { Code = 4, Name = "Пылесосы" });
        store.Categories.Add(new Category { Code = 5, Name = "Телевизоры" });
    }

    private static void FillProducts(DataStore store)
    {
        store.Products.Add(new Product { Code = 1, Name = "Холодильник Indesit", CategoryCode = 1 });
        store.Products.Add(new Product { Code = 2, Name = "Холодильник Atlant", CategoryCode = 1 });
        store.Products.Add(new Product { Code = 3, Name = "Стиральная машина Bosch", CategoryCode = 2 });
        store.Products.Add(new Product { Code = 4, Name = "Стиральная машина Candy", CategoryCode = 2 });
        store.Products.Add(new Product { Code = 5, Name = "Плита Gorenje", CategoryCode = 3 });
        store.Products.Add(new Product { Code = 6, Name = "Плита Hansa", CategoryCode = 3 });
        store.Products.Add(new Product { Code = 7, Name = "Пылесос Dyson", CategoryCode = 4 });
        store.Products.Add(new Product { Code = 8, Name = "Пылесос Philips", CategoryCode = 4 });
        store.Products.Add(new Product { Code = 9, Name = "Телевизор Samsung", CategoryCode = 5 });
        store.Products.Add(new Product { Code = 10, Name = "Телевизор LG", CategoryCode = 5 });
    }

    
    private static void FillSales(DataStore store)
    {
        store.Sales.Add(new Sale { Number = 1, SaleDate = new DateTime(2025, 1, 5), ProductCode = 1, Price = 32000, BuyerName = "Иванов Иван Иванович" });
        store.Sales.Add(new Sale { Number = 2, SaleDate = new DateTime(2025, 1, 17), ProductCode = 3, Price = 28500, InstallationPrice = 1500, WarrantyPrice = 2000, DiscountPercent = 5, BuyerName = "Петрова Анна Сергеевна" });
        store.Sales.Add(new Sale { Number = 3, SaleDate = new DateTime(2025, 2, 2), ProductCode = 9, Price = 54000, WarrantyPrice = 3000, DiscountPercent = 10, BuyerName = "Сидоров Пётр Олегович" });
        store.Sales.Add(new Sale { Number = 4, SaleDate = new DateTime(2025, 2, 14), ProductCode = 7, Price = 39900, BuyerName = "Петрова Анна Сергеевна" });
        store.Sales.Add(new Sale { Number = 5, SaleDate = new DateTime(2025, 3, 3), ProductCode = 5, Price = 21000, InstallationPrice = 2500, BuyerName = "Кузнецова Ольга Игоревна" });
        store.Sales.Add(new Sale { Number = 6, SaleDate = new DateTime(2025, 3, 21), ProductCode = 2, Price = 36000, WarrantyPrice = 2500, DiscountPercent = 3, BuyerName = "Иванов Иван Иванович" });
        store.Sales.Add(new Sale { Number = 7, SaleDate = new DateTime(2025, 4, 8), ProductCode = 4, Price = 25000, InstallationPrice = 1500, WarrantyPrice = 1500, BuyerName = "Смирнов Алексей Васильевич" });
        store.Sales.Add(new Sale { Number = 8, SaleDate = new DateTime(2025, 4, 30), ProductCode = 10, Price = 61000, WarrantyPrice = 4000, DiscountPercent = 7, BuyerName = "Попова Мария Андреевна" });
        store.Sales.Add(new Sale { Number = 9, SaleDate = new DateTime(2025, 5, 12), ProductCode = 8, Price = 15000, WarrantyPrice = 1000, BuyerName = "Кузнецова Ольга Игоревна" });
        store.Sales.Add(new Sale { Number = 10, SaleDate = new DateTime(2025, 5, 27), ProductCode = 6, Price = 19500, InstallationPrice = 2000, DiscountPercent = 5, BuyerName = "Соколов Дмитрий Павлович" });
        store.Sales.Add(new Sale { Number = 11, SaleDate = new DateTime(2025, 6, 9), ProductCode = 1, Price = 33000, WarrantyPrice = 1500, BuyerName = "Смирнов Алексей Васильевич" });
        store.Sales.Add(new Sale { Number = 12, SaleDate = new DateTime(2025, 7, 1), ProductCode = 9, Price = 48000, DiscountPercent = 15, BuyerName = "Попова Мария Андреевна" });
        store.Sales.Add(new Sale { Number = 13, SaleDate = new DateTime(2025, 7, 19), ProductCode = 3, Price = 29000, InstallationPrice = 1500, WarrantyPrice = 2000, BuyerName = "Соколов Дмитрий Павлович" });
        store.Sales.Add(new Sale { Number = 14, SaleDate = new DateTime(2025, 8, 23), ProductCode = 7, Price = 42000, WarrantyPrice = 3500, BuyerName = "Сидоров Пётр Олегович" });
        store.Sales.Add(new Sale { Number = 15, SaleDate = new DateTime(2025, 9, 10), ProductCode = 4, Price = 24000, BuyerName = "Петрова Анна Сергеевна" });
        store.Sales.Add(new Sale { Number = 16, SaleDate = new DateTime(2025, 10, 2), ProductCode = 10, Price = 57000, InstallationPrice = 2500, WarrantyPrice = 4000, DiscountPercent = 10, BuyerName = "Иванов Иван Иванович" });
        store.Sales.Add(new Sale { Number = 17, SaleDate = new DateTime(2025, 11, 15), ProductCode = 5, Price = 23000, InstallationPrice = 2500, DiscountPercent = 5, BuyerName = "Кузнецова Ольга Игоревна" });
        store.Sales.Add(new Sale { Number = 18, SaleDate = new DateTime(2025, 12, 1), ProductCode = 2, Price = 35000, WarrantyPrice = 2500, BuyerName = "Попова Мария Андреевна" });

        
        foreach (Sale sale in store.Sales)
        {
            sale.CategoryCode = store.Products.First(p => p.Code == sale.ProductCode).CategoryCode;
        }
    }

    private static void FillAccounts(DataStore store)
    {
        store.Accounts.Add(new Account { Login = "admin", Password = "admin" });
        store.Accounts.Add(new Account { Login = "user", Password = "user" });
    }
}