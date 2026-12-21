using HomeApplianceStore.Models;

namespace HomeApplianceStore.Services;
// Свои методы поиска
public static class OwnSearch
{
    // Линейный поиск
    public static List<Sale> LinearByBuyer(List<Sale> sales, string buyerPart)
    {
        List<Sale> found = new List<Sale>();
        string part = buyerPart.ToLower();

        for (int i = 0; i < sales.Count; i++)
        {
            if (sales[i].BuyerName.ToLower().Contains(part))
            {
                found.Add(sales[i]);
            }
        }

        return found;
    }

    // Двоичный поиск
    public static Sale? BinaryByNumber(List<Sale> sortedSales, int number)
    {
        int left = 0;
        int right = sortedSales.Count - 1;

        while (left <= right)
        {
            int middle = (left + right) / 2;

            if (sortedSales[middle].Number == number)
            {
                return sortedSales[middle];
            }

            if (sortedSales[middle].Number < number)
            {
                left = middle + 1;
            }
            else
            {
                right = middle - 1;
            }
        }

        return null;
    }
}
