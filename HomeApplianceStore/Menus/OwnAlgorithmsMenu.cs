using HomeApplianceStore.Models;
using HomeApplianceStore.Services;
using HomeApplianceStore.Storage;
using HomeApplianceStore.UI;

namespace HomeApplianceStore.Menus;
// Меню со своими алгоритмами поиска и сортировки
public class OwnAlgorithmsMenu : ConsoleMenu
{
    private readonly DataStore _store;

    public OwnAlgorithmsMenu(DataStore store) : base("Свои алгоритмы", "Назад")
    {
        _store = store;

        AddItem(1, "Линейный поиск по ФИО покупателя", SearchByBuyer);
        AddItem(2, "Двоичный поиск по номеру продажи", SearchByNumber);
        AddItem(3, "Сортировка выбором по дате", SortByDate);
        AddItem(4, "Пузырьковая сортировка: покупатель, дата", SortByBuyerDate);
        AddItem(5, "Сортировка вставками: категория, товар, дата", SortByCategoryProduct);
    }

    private void SearchByBuyer()
    {
        string part = ConsoleInput.ReadText("ФИО покупателя (часть): ");
        List<Sale> found = OwnSearch.LinearByBuyer(_store.Sales, part);
        ShowSales(found, "Линейный поиск");
    }

    private void SearchByNumber()
    {
        if (!int.TryParse(ConsoleInput.ReadText("Номер продажи: "), out int number))
        {
            Console.WriteLine("Номер должен быть числом.");
            return;
        }

        List<Sale> sorted = OwnSort.SelectionByNumber(_store.Sales);
        Sale? found = OwnSearch.BinaryByNumber(sorted, number);

        if (found == null)
        {
            Console.WriteLine("Продажа с таким номером не найдена.");
            return;
        }

        ShowSales(new List<Sale> { found }, "Двоичный поиск");
    }

    private void SortByDate()
    {
        ShowSales(OwnSort.SelectionByDate(_store.Sales), "Сортировка выбором по дате");
    }

    private void SortByBuyerDate()
    {
        ShowSales(OwnSort.BubbleByBuyerDate(_store.Sales), "Пузырьковая сортировка");
    }

    private void SortByCategoryProduct()
    {
        ShowSales(OwnSort.InsertionByCategoryProductDate(_store.Sales), "Сортировка вставками");
    }

    private void ShowSales(List<Sale> sales, string title)
    {
        Console.WriteLine($"=== {title}: найдено {sales.Count} ===");
        ConsoleTable.PrintSales(sales, _store);
        Console.WriteLine("Нажмите Enter, чтобы вернуться в меню...");
        Console.ReadLine();
    }
}