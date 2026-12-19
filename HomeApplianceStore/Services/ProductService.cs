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
        _store.Products.Add(new Product { Code = code, Name = name, CategoryCode = categoryCode });
    }

    // Меняет название и категорию
    public void Update(Product product, string name, int categoryCode)
    {
        product.Name = name;
        product.CategoryCode = categoryCode;

        foreach (Sale sale in _store.Sales.Where(s => s.ProductCode == product.Code))
        {
            sale.CategoryCode = categoryCode;
        }
    }

    public void Delete(Product product)
    {
        _store.Products.Remove(product);
    }
}