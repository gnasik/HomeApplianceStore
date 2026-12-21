using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Services;

// Работа со справочником товаров
public class ProductService
{
    private readonly DataStore _store;

    public ProductService(DataStore store)
    {
        _store = store;
    }

    public Product? FindByCode(int code)
    {
        return _store.Products.FirstOrDefault(p => p.Code == code);
    }

    public bool IsNameValid(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && name.Length <= AppSettings.ProductNameLength;
    }

    // Есть ли продажи этого товара
    public bool HasSales(int productCode)
    {
        return _store.Sales.Any(s => s.ProductCode == productCode);
    }

    public void Add(string name, int categoryCode)
    {
        int code = _store.Products.Select(p => p.Code).DefaultIfEmpty(0).Max() + 1;
        _store.Products.Add(new Product(code, name, categoryCode));
    }

    // Меняет название и категорию
    public void Update(Product product, string name, int categoryCode)
    {
        int index = _store.Products.IndexOf(product);
        _store.Products[index] = new Product(product.Code, name, categoryCode);

        for (int i = 0; i < _store.Sales.Count; i++)
        {
            Sale sale = _store.Sales[i];
            if (sale.ProductCode == product.Code)
            {
                _store.Sales[i] = new Sale(sale.Number, sale.SaleDate, categoryCode, sale.ProductCode,
                                           sale.Price, sale.InstallationPrice, sale.WarrantyPrice,
                                           sale.BuyerName, sale.DiscountPercent);
            }
        }
    }

    public void Delete(Product product)
    {
        _store.Products.Remove(product);
    }
}