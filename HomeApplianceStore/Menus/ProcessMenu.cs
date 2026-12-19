using System.Globalization;
using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Services;
using HomeApplianceStore.Storage;
using HomeApplianceStore.UI;

namespace HomeApplianceStore.Menus;


public class ProcessMenu : ConsoleMenu
{
    private readonly DataStore _store;

    public ProcessMenu(DataStore store) : base("Обработка", "Назад")
    {
        _store = store;

        AddItem(1, "Поиск продаж", Search);
        AddItem(2, "Сортировка: категория → наименование → дата", () =>
            SortAndShow(SaleSorter.ByCategoryProductDate(_store), "Сортировка: категория, наименование, дата", "sort_category"));
        AddItem(3, "Сортировка: покупатель → дата", () =>
            SortAndShow(SaleSorter.ByBuyerDate(), "Сортировка: покупатель, дата", "sort_buyer"));
        AddItem(4, "Сортировка: дата", () =>
            SortAndShow(SaleSorter.ByDate(), "Сортировка: дата", "sort_date"));
        AddItem(5, "Отчёты", () => new ReportMenu(store).Run());
    }

    // Поиск 
    private void Search()
    {
        Console.WriteLine("Пустой ввод (просто Enter) означает, что параметр не используется.");

        if (!ReadOptionalDate("Дата продажи с (дд.мм.гггг): ", out DateTime? from))
        {
            return;
        }

        if (!ReadOptionalDate("Дата продажи по (дд.мм.гггг): ", out DateTime? to))
        {
            return;
        }

        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            Console.WriteLine("Дата «с» не может быть позже даты «по».");
            return;
        }

        string buyer = ConsoleInput.ReadText("ФИО покупателя (часть фамилии или имени): ");

        if (!ReadOptionalCategory(out int? categoryCode))
        {
            return;
        }

        string product = ConsoleInput.ReadText("Наименование товара (часть названия): ");

        var criteria = new SearchCriteria
        {
            DateFrom = from,
            DateTo = to,
            BuyerPart = buyer,
            CategoryCode = categoryCode,
            ProductPart = product
        };

        List<Sale> found = SaleSearch.Find(_store, criteria);
        ShowResult(found, "Результаты поиска", "search");
    }

   
    private static bool ReadOptionalDate(string prompt, out DateTime? value)
    {
        value = null;
        string text = ConsoleInput.ReadText(prompt);

        if (text.Length == 0)
        {
            return true;
        }

        if (!DateTime.TryParseExact(text, AppSettings.DateFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
        {
            Console.WriteLine("Дата введена неверно. Формат: дд.мм.гггг.");
            return false;
        }

        value = date;
        return true;
    }

   
    private bool ReadOptionalCategory(out int? categoryCode)
    {
        categoryCode = null;

        if (!ConsoleInput.Confirm("Фильтровать по категории?"))
        {
            return true;
        }

        ConsoleTable.PrintCategories(_store.Categories);

        if (!ConsoleInput.TryReadInt("Код категории: ", out int code) ||
            !_store.Categories.Any(c => c.Code == code))
        {
            Console.WriteLine("Категории с таким кодом нет.");
            return false;
        }

        categoryCode = code;
        return true;
    }

    // Сортировка 

    private void SortAndShow(Comparison<Sale> comparison, string heading, string filePrefix)
    {
        List<Sale> sorted = SaleSorter.Sorted(_store.Sales, comparison);
        ShowResult(sorted, heading, filePrefix);
    }

    // Вывод результата 


    private void ShowResult(List<Sale> sales, string heading, string filePrefix)
    {
        List<string> lines = ConsoleTable.SalesLines(sales, _store);

        Console.WriteLine();
        Console.WriteLine(heading);
        foreach (string line in lines)
        {
            Console.WriteLine(line);
        }

        if (sales.Count > 0 && ConsoleInput.Confirm("Сохранить результат в текстовый файл?"))
        {
            string path = TextReportWriter.Save(filePrefix, heading, lines);
            Console.WriteLine($"Файл сохранён: {path}");
        }

        ConsoleInput.ReadText("\nНажмите Enter, чтобы вернуться в меню...");
    }
}