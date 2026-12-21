using HomeApplianceStore.Models;

namespace HomeApplianceStore.Services;
// Свои алгоритмы сортировки
public static class OwnSort
{
    // Сортировка выбором по дате продажи
    public static List<Sale> SelectionByDate(List<Sale> sales)
    {
        return SelectionSort(sales, CompareByDate);
    }

    // Сортировка выбором по номеру продажи 
    public static List<Sale> SelectionByNumber(List<Sale> sales)
    {
        return SelectionSort(sales, CompareByNumber);
    }

    // Пузырьковая сортировка
    public static List<Sale> BubbleByBuyerDate(List<Sale> sales)
    {
        List<Sale> result = new List<Sale>(sales);

        for (int i = 0; i < result.Count - 1; i++)
        {
            for (int j = 0; j < result.Count - 1 - i; j++)
            {
                if (CompareByBuyerDate(result[j], result[j + 1]) > 0)
                {
                    Swap(result, j, j + 1);
                }
            }
        }

        return result;
    }

    // Сортировка вставками
    public static List<Sale> InsertionByCategoryProductDate(List<Sale> sales)
    {
        List<Sale> result = new List<Sale>(sales);

        for (int i = 1; i < result.Count; i++)
        {
            Sale current = result[i];
            int j = i - 1;

            while (j >= 0 && CompareByCategoryProductDate(result[j], current) > 0)
            {
                result[j + 1] = result[j];
                j--;
            }

            result[j + 1] = current;
        }

        return result;
    }

    // Общая часть сортировки выбором
    private static List<Sale> SelectionSort(List<Sale> sales, Comparison<Sale> compare)
    {
        List<Sale> result = new List<Sale>(sales);

        for (int i = 0; i < result.Count - 1; i++)
        {
            int minIndex = i;

            for (int j = i + 1; j < result.Count; j++)
            {
                if (compare(result[j], result[minIndex]) < 0)
                {
                    minIndex = j;
                }
            }

            Swap(result, i, minIndex);
        }

        return result;
    }

    private static int CompareByDate(Sale a, Sale b)
    {
        return a.SaleDate.CompareTo(b.SaleDate);
    }

    private static int CompareByNumber(Sale a, Sale b)
    {
        return a.Number.CompareTo(b.Number);
    }

    private static int CompareByBuyerDate(Sale a, Sale b)
    {
        int byBuyer = string.Compare(a.BuyerName, b.BuyerName, StringComparison.CurrentCulture);
        if (byBuyer != 0)
        {
            return byBuyer;
        }

        return CompareByDate(a, b);
    }

    private static int CompareByCategoryProductDate(Sale a, Sale b)
    {
        int byCategory = a.CategoryCode.CompareTo(b.CategoryCode);
        if (byCategory != 0)
        {
            return byCategory;
        }

        int byProduct = a.ProductCode.CompareTo(b.ProductCode);
        if (byProduct != 0)
        {
            return byProduct;
        }

        return CompareByDate(a, b);
    }

    private static void Swap(List<Sale> list, int first, int second)
    {
        Sale temp = list[first];
        list[first] = list[second];
        list[second] = temp;
    }
}
