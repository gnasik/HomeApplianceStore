using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Services;

// Работа со справочником категорий
public class CategoryService
{
    private readonly DataStore _store;

    public CategoryService(DataStore store)
    {
        _store = store;
    }

    public Category? FindByCode(int code)
    {
        return _store.Categories.FirstOrDefault(c => c.Code == code);
    }

    
    public bool IsNameValid(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && name.Length <= AppSettings.CategoryNameLength;
    }

    
    public bool IsNameFree(string name, int? exceptCode = null)
    {
        return !_store.Categories.Any(c =>
            c.Code != exceptCode &&
            c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public bool HasProducts(int categoryCode)
    {
        return _store.Products.Any(p => p.CategoryCode == categoryCode);
    }


    public void Add(string name)
    {
        int code = _store.Categories.Select(c => c.Code).DefaultIfEmpty(0).Max() + 1;
        _store.Categories.Add(new Category(code, name));
    }

    public void Rename(Category category, string name)
    {
        int index = _store.Categories.IndexOf(category);
        _store.Categories[index] = new Category(category.Code, name);
    }

    public void Delete(Category category)
    {
        _store.Categories.Remove(category);
    }
}