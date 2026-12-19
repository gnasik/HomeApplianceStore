using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Services;


public static class SaleSearch
{
    public static List<Sale> Find(DataStore store, SearchCriteria criteria)
    {
        IEnumerable<Sale> result = store.Sales;

        if (criteria.DateFrom.HasValue)
        {
            result = result.Where(s => s.SaleDate.Date >= criteria.DateFrom.Value.Date);
        }

        if (criteria.DateTo.HasValue)
        {
            result = result.Where(s => s.SaleDate.Date <= criteria.DateTo.Value.Date);
        }

        if (!string.IsNullOrEmpty(criteria.BuyerPart))
        {
            result = result.Where(s =>
                s.BuyerName.Contains(criteria.BuyerPart, StringComparison.CurrentCultureIgnoreCase));
        }

        if (criteria.CategoryCode.HasValue)
        {
            result = result.Where(s => s.CategoryCode == criteria.CategoryCode.Value);
        }

        if (!string.IsNullOrEmpty(criteria.ProductPart))
        {
            result = result.Where(s =>
                store.GetProductName(s.ProductCode).Contains(criteria.ProductPart, StringComparison.CurrentCultureIgnoreCase));
        }

        return result.ToList();
    }
}