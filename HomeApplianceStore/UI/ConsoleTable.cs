using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Services;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.UI;

// Оформление таблиц
public static class ConsoleTable
{
    private const string SalesRowFormat = "{0,3} {1,10} {2,-16} {3,-19} {4,9:F2} {5,8:F2} {6,8:F2} {7,6:F0} {8,-21} {9,10:F2}";
    private const int SeparatorWidth = 119;
    private static readonly string CategoryRowFormat = "{0,5} | {1,-" + AppSettings.CategoryNameLength + "}";
    private static readonly string ProductRowFormat =
        "{0,5} | {1,-" + AppSettings.CategoryNameLength + "} | {2,-" + AppSettings.ProductNameLength + "}";

    // Продажи 

    public static void PrintSales(List<Sale> sales, DataStore store)
    {
        foreach (string line in SalesLines(sales, store))
        {
            Console.WriteLine(line);
        }
    }

    public static List<string> SalesLines(List<Sale> sales, DataStore store)
    {
        var lines = new List<string>();

        if (sales.Count == 0)
        {
            lines.Add("Данных нет.");
            return lines;
        }

        lines.Add(string.Format(SalesRowFormat,
            "№", "Дата", "Категория", "Товар", "Цена", "Устан.", "Гарант.", "Скидка", "Покупатель", "Итого"));
        lines.Add(new string('-', SeparatorWidth));

        foreach (Sale sale in sales)
        {
            lines.Add(SaleRow(sale, store));
        }

        decimal total = sales.Sum(s => PriceCalculator.CalculateTotal(s));
        lines.Add(new string('-', SeparatorWidth));
        lines.Add($"Записей: {sales.Count}. Итого по выборке: {total:F2}");

        return lines;
    }

    private static string SaleRow(Sale sale, DataStore store)
    {
        return string.Format(SalesRowFormat,
            sale.Number,
            sale.SaleDate.ToString(AppSettings.DateFormat),
            Fit(store.GetCategoryName(sale.CategoryCode), 16),
            Fit(store.GetProductName(sale.ProductCode), 19),
            sale.Price,
            sale.InstallationPrice,
            sale.WarrantyPrice,
            sale.DiscountPercent,
            Fit(sale.BuyerName, 21),
            PriceCalculator.CalculateTotal(sale));
    }

    // Справочники 

    public static void PrintCategories(List<Category> categories)
    {
        if (categories.Count == 0)
        {
            Console.WriteLine("Данных нет.");
            return;
        }

        Console.WriteLine(string.Format(CategoryRowFormat, "Код", "Название"));
        Console.WriteLine(new string('-', SeparatorWidth));

        foreach (Category category in categories)
        {
            Console.WriteLine(string.Format(CategoryRowFormat, category.Code, category.Name));
        }
    }

    public static void PrintProducts(List<Product> products, DataStore store)
    {
        if (products.Count == 0)
        {
            Console.WriteLine("Данных нет.");
            return;
        }

        Console.WriteLine(string.Format(ProductRowFormat, "Код", "Категория", "Название"));
        Console.WriteLine(new string('-', SeparatorWidth));

        foreach (Product product in products)
        {
            Console.WriteLine(string.Format(ProductRowFormat,
                product.Code,
                Fit(store.GetCategoryName(product.CategoryCode), AppSettings.CategoryNameLength),
                Fit(product.Name, AppSettings.ProductNameLength)));
        }
    }

    // Общее 

    // Обрезает слишком длинный текст
    private static string Fit(string text, int width)
    {
        return text.Length <= width ? text : text[..(width - 1)] + "…";
    }
}