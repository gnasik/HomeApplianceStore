using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Services;
using HomeApplianceStore.Storage;
using HomeApplianceStore.UI;

namespace HomeApplianceStore.Menus;

// Справочники
public class ReferenceMenu : ConsoleMenu
{
    private readonly DataStore _store;
    private readonly CategoryService _categoryService;
    private readonly ProductService _productService;

    public ReferenceMenu(DataStore store) : base("Справочники", "Назад")
    {
        _store = store;
        _categoryService = new CategoryService(store);
        _productService = new ProductService(store);

        AddItem(1, "Категории: просмотр", ShowCategories);
        AddItem(2, "Категории: добавить", AddCategory);
        AddItem(3, "Категории: изменить", EditCategory);
        AddItem(4, "Категории: удалить", DeleteCategory);
        AddItem(5, "Товары: просмотр", ShowProducts);
        AddItem(6, "Товары: добавить", AddProduct);
        AddItem(7, "Товары: изменить", EditProduct);
        AddItem(8, "Товары: удалить", DeleteProduct);
    }

    // Категории 

    private void ShowCategories()
    {
        ConsoleTable.PrintCategories(_store.Categories);
        Pause();
    }

    private void AddCategory()
    {
        string name = ConsoleInput.ReadText("Название новой категории: ");

        if (!_categoryService.IsNameValid(name))
        {
            Console.WriteLine($"Название не может быть пустым и длиннее {AppSettings.CategoryNameLength} символов.");
            return;
        }

        if (!_categoryService.IsNameFree(name))
        {
            Console.WriteLine("Категория с таким названием уже есть.");
            return;
        }

        _categoryService.Add(name);
        SaveAndReport("Категория добавлена.");
    }

    private void EditCategory()
    {
        Category? category = AskCategory();
        if (category == null)
        {
            return;
        }

        string input = ConsoleInput.ReadText($"Новое название (Enter — оставить «{category.Name}»): ");
        if (input.Length == 0)
        {
            Console.WriteLine("Изменений нет.");
            return;
        }

        if (!_categoryService.IsNameValid(input))
        {
            Console.WriteLine($"Название не может быть пустым и длиннее {AppSettings.CategoryNameLength} символов.");
            return;
        }

        if (!_categoryService.IsNameFree(input, category.Code))
        {
            Console.WriteLine("Категория с таким названием уже есть.");
            return;
        }

        _categoryService.Rename(category, input);
        SaveAndReport("Категория изменена.");
    }

    private void DeleteCategory()
    {
        Category? category = AskCategory();
        if (category == null)
        {
            return;
        }

        if (_categoryService.HasProducts(category.Code))
        {
            Console.WriteLine("Нельзя удалить категорию: к ней привязаны товары. Сначала удалите эти товары.");
            return;
        }

        if (!ConsoleInput.Confirm("Вы действительно хотите удалить запись?"))
        {
            Console.WriteLine("Удаление отменено.");
            return;
        }

        _categoryService.Delete(category);
        SaveAndReport("Категория удалена.");
    }

    
    private Category? AskCategory()
    {
        ConsoleTable.PrintCategories(_store.Categories);

        if (!ConsoleInput.TryReadInt("Код категории: ", out int code))
        {
            Console.WriteLine("Нужно ввести число.");
            return null;
        }

        Category? category = _categoryService.FindByCode(code);
        if (category == null)
        {
            Console.WriteLine("Категории с таким кодом нет.");
        }
        return category;
    }

    // Товары 

    private void ShowProducts()
    {
        ConsoleTable.PrintProducts(_store.Products, _store);
        Pause();
    }

    private void AddProduct()
    {
        Category? category = AskCategory();
        if (category == null)
        {
            return;
        }

        string name = ConsoleInput.ReadText("Название товара: ");
        if (!_productService.IsNameValid(name))
        {
            Console.WriteLine($"Название не может быть пустым и длиннее {AppSettings.ProductNameLength} символов.");
            return;
        }

        _productService.Add(name, category.Code);
        SaveAndReport("Товар добавлен.");
    }

    private void EditProduct()
    {
        Product? product = AskProduct();
        if (product == null)
        {
            return;
        }

        string input = ConsoleInput.ReadText($"Новое название (Enter — оставить «{product.Name}»): ");
        string name = input.Length == 0 ? product.Name : input;
        if (!_productService.IsNameValid(name))
        {
            Console.WriteLine($"Название не может быть пустым и длиннее {AppSettings.ProductNameLength} символов.");
            return;
        }

        Category? category = AskCategory();
        if (category == null)
        {
            return;
        }

        _productService.Update(product, name, category.Code);
        SaveAndReport("Товар изменён.");
    }

    private void DeleteProduct()
    {
        Product? product = AskProduct();
        if (product == null)
        {
            return;
        }

        if (_productService.HasSales(product.Code))
        {
            Console.WriteLine("Нельзя удалить товар: по нему есть продажи. История продаж должна сохраниться.");
            return;
        }

        if (!ConsoleInput.Confirm("Вы действительно хотите удалить запись?"))
        {
            Console.WriteLine("Удаление отменено.");
            return;
        }

        _productService.Delete(product);
        SaveAndReport("Товар удалён.");
    }

    
    private Product? AskProduct()
    {
        ConsoleTable.PrintProducts(_store.Products, _store);

        if (!ConsoleInput.TryReadInt("Код товара: ", out int code))
        {
            Console.WriteLine("Нужно ввести число.");
            return null;
        }

        Product? product = _productService.FindByCode(code);
        if (product == null)
        {
            Console.WriteLine("Товара с таким кодом нет.");
        }
        return product;
    }

    // Общее

    
    private void SaveAndReport(string message)
    {
        _store.Save();
        Console.WriteLine(message);
    }

    private static void Pause()
    {
        ConsoleInput.ReadText("\nНажмите Enter, чтобы продолжить...");
    }
}