using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Services;

// Варианты сортировки продаж
public static class SaleSorter
{
    
    public static List<Sale> Sorted(List<Sale> sales, Comparison<Sale> comparison)
    {
        var copy = new List<Sale>(sales);
        copy.Sort(comparison);
        return copy;
    }

    // Вложенная сортировка
    public static Comparison<Sale> ByCategoryProductDate(DataStore store)
    {
        return (a, b) =>
        {
            int result = CompareText(store.GetCategoryName(a.CategoryCode), store.GetCategoryName(b.CategoryCode));
            if (result != 0)
            {
                return result;
            }

            result = CompareText(store.GetProductName(a.ProductCode), store.GetProductName(b.ProductCode));
            if (result != 0)
            {
                return result;
            }

            return a.SaleDate.CompareTo(b.SaleDate);
        };
    }

    
    public static Comparison<Sale> ByBuyerDate()
    {
        return (a, b) =>
        {
            int result = CompareText(a.BuyerName, b.BuyerName);
            if (result != 0)
            {
                return result;
            }

            return a.SaleDate.CompareTo(b.SaleDate);
        };
    }

    // Дата продажи
    public static Comparison<Sale> ByDate()
    {
        return (a, b) => a.SaleDate.CompareTo(b.SaleDate);
    }

    // Сравнение текста без учёта регистра
    private static int CompareText(string x, string y)
    {
        return string.Compare(x, y, StringComparison.CurrentCultureIgnoreCase);
    }
}