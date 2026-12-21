using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Services;

// Работа с продажами
public class SaleService
{
    private readonly DataStore _store;

    public SaleService(DataStore store)
    {
        _store = store;
    }

    public Sale? FindByNumber(int number)
    {
        return _store.Sales.FirstOrDefault(s => s.Number == number);
    }

   
    public int NextNumber()
    {
        return _store.Sales.Select(s => s.Number).DefaultIfEmpty(0).Max() + 1;
    }

    //Проверки ввода

    
    public bool IsDateValid(DateTime date)
    {
        return date.Date <= DateTime.Today;
    }

    
    public bool IsPriceValid(decimal price)
    {
        return price > 0;
    }

    
    public bool IsOptionalMoneyValid(decimal value)
    {
        return value >= 0;
    }

    public bool IsDiscountValid(decimal discount)
    {
        return discount >= 0 && discount <= AppSettings.PercentBase;
    }

    public bool IsBuyerNameValid(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && name.Length <= AppSettings.BuyerNameLength;
    }

    // Изменение данных

    public void Add(Sale sale)
    {
        _store.Sales.Add(sale);
    }


    public void Update(Sale target, Sale draft)
    {
        int index = _store.Sales.IndexOf(target);
        _store.Sales[index] = new Sale(target.Number, draft.SaleDate, draft.CategoryCode, draft.ProductCode,
                                       draft.Price, draft.InstallationPrice, draft.WarrantyPrice,
                                       draft.BuyerName, draft.DiscountPercent);
    }

    public void Delete(Sale sale)
    {
        _store.Sales.Remove(sale);
    }
}