using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Services;
using HomeApplianceStore.Storage;
using HomeApplianceStore.UI;

namespace HomeApplianceStore.Menus;

// Продажи: просмотр, добавление, изменение, удаление
public class SalesMenu : ConsoleMenu
{
    private readonly DataStore _store;
    private readonly SaleService _saleService;
    private readonly ProductService _productService;

    public SalesMenu(DataStore store) : base("Продажи", "Назад")
    {
        _store = store;
        _saleService = new SaleService(store);
        _productService = new ProductService(store);

        AddItem(1, "Просмотр продаж", ShowSales);
        AddItem(2, "Добавить продажу", AddSale);
        AddItem(3, "Изменить продажу", EditSale);
        AddItem(4, "Удалить продажу", DeleteSale);
    }

    //Просмотр 

    private void ShowSales()
    {
        ConsoleTable.PrintSales(_store.Sales, _store);
        ConsoleInput.ReadText("\nНажмите Enter, чтобы продолжить...");
    }

    //Добавление 

    private void AddSale()
    {
        var sale = new Sale { Number = _saleService.NextNumber() };

        if (!ReadSaleFields(sale) || !ConsoleInput.Confirm("Сохранить продажу?"))
        {
            Console.WriteLine("Продажа не сохранена.");
            return;
        }

        _saleService.Add(sale);
        SaveAndReport("Продажа добавлена.");
    }

    //Изменение 

    private void EditSale()
    {
        Sale? sale = AskSale();
        if (sale == null)
        {
            return;
        }

        Console.WriteLine("Введите все поля заново:");
        var draft = new Sale { Number = sale.Number };

        if (!ReadSaleFields(draft) || !ConsoleInput.Confirm("Сохранить изменения?"))
        {
            Console.WriteLine("Изменения не сохранены.");
            return;
        }

        _saleService.Update(sale, draft);
        SaveAndReport("Продажа изменена.");
    }

    //Удаление

    private void DeleteSale()
    {
        Sale? sale = AskSale();
        if (sale == null)
        {
            return;
        }

        if (!ConsoleInput.Confirm("Вы действительно хотите удалить запись?"))
        {
            Console.WriteLine("Удаление отменено.");
            return;
        }

        _saleService.Delete(sale);
        SaveAndReport("Продажа удалена.");
    }

    //Ввод полей

    
    private bool ReadSaleFields(Sale draft)
    {
        if (!ReadProduct(draft))
        {
            return false;
        }

        if (!ConsoleInput.TryReadDate("Дата продажи (дд.мм.гггг): ", out DateTime date) || !_saleService.IsDateValid(date))
        {
            Console.WriteLine("Дата введена неверно или она позже сегодняшней.");
            return false;
        }
        draft.SaleDate = date;

        if (!ConsoleInput.TryReadDecimal("Цена товара: ", out decimal price) || !_saleService.IsPriceValid(price))
        {
            Console.WriteLine("Цена должна быть числом больше нуля.");
            return false;
        }
        draft.Price = price;

        if (!ReadOptionalMoney("Цена за установку (0 — установки нет): ", out decimal installation))
        {
            return false;
        }
        draft.InstallationPrice = installation;

        if (!ReadOptionalMoney("Цена за гарантию (0 — гарантии нет): ", out decimal warranty))
        {
            return false;
        }
        draft.WarrantyPrice = warranty;

        string buyer = ConsoleInput.ReadText("ФИО покупателя: ");
        if (!_saleService.IsBuyerNameValid(buyer))
        {
            Console.WriteLine($"ФИО не может быть пустым и длиннее {AppSettings.BuyerNameLength} символов.");
            return false;
        }
        draft.BuyerName = buyer;

        if (!ConsoleInput.TryReadDecimal("Скидка, % (от 0 до 100): ", out decimal discount) || !_saleService.IsDiscountValid(discount))
        {
            Console.WriteLine("Скидка должна быть от 0 до 100.");
            return false;
        }
        draft.DiscountPercent = discount;

        Console.WriteLine($"Итого к оплате: {PriceCalculator.CalculateTotal(draft):F2}");
        return true;
    }

    // Показывает список товаров и берёт товар по коду, категория подставляется из товара
    private bool ReadProduct(Sale draft)
    {
        ConsoleTable.PrintProducts(_store.Products, _store);

        if (!ConsoleInput.TryReadInt("Код товара: ", out int code))
        {
            Console.WriteLine("Нужно ввести число.");
            return false;
        }

        Product? product = _productService.FindByCode(code);
        if (product == null)
        {
            Console.WriteLine("Товара с таким кодом нет.");
            return false;
        }

        draft.ProductCode = product.Code;
        draft.CategoryCode = product.CategoryCode;
        return true;
    }

    // Сумма, которая может быть 0 
    private bool ReadOptionalMoney(string prompt, out decimal value)
    {
        if (!ConsoleInput.TryReadDecimal(prompt, out value) || !_saleService.IsOptionalMoneyValid(value))
        {
            Console.WriteLine("Нужно число не меньше нуля.");
            return false;
        }
        return true;
    }

    // Показывает список продаж и просит номер, возвращает найденную продажу или null
    private Sale? AskSale()
    {
        ConsoleTable.PrintSales(_store.Sales, _store);

        if (!ConsoleInput.TryReadInt("Номер продажи: ", out int number))
        {
            Console.WriteLine("Нужно ввести число.");
            return null;
        }

        Sale? sale = _saleService.FindByNumber(number);
        if (sale == null)
        {
            Console.WriteLine("Продажи с таким номером нет.");
        }
        return sale;
    }

    //Общее 

    private void SaveAndReport(string message)
    {
        _store.Save();
        Console.WriteLine(message);
    }
}