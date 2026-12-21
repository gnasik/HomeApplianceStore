using HomeApplianceStore.Models;
using HomeApplianceStore.Repositories;

namespace HomeApplianceStore.Storage;

// Все данные программы
public class DataStore
{
    private readonly CategoryRepository _categories = new();
    private readonly ProductRepository _products = new();
    private readonly SaleRepository _sales = new();
    private readonly AccountRepository _accounts = new();

    public List<Category> Categories { get; private set; } = new();
    public List<Product> Products { get; private set; } = new();
    public List<Sale> Sales { get; private set; } = new();
    public List<Account> Accounts { get; private set; } = new();

    public void Load()
    {
        Categories = _categories.LoadAll();
        Products = _products.LoadAll();
        Sales = _sales.LoadAll();
        Accounts = _accounts.LoadAll();
    }

    public void Save()
    {
        _categories.SaveAll(Categories);
        _products.SaveAll(Products);
        _sales.SaveAll(Sales);
        _accounts.SaveAll(Accounts);
    }

    public string GetCategoryName(int code) =>
        Categories.FirstOrDefault(c => c.Code == code)?.Name ?? "—";

    public string GetProductName(int code) =>
        Products.FirstOrDefault(p => p.Code == code)?.Name ?? "—";
}