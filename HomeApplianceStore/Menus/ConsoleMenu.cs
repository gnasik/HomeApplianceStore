using HomeApplianceStore.UI;

namespace HomeApplianceStore.Menus;


public abstract class ConsoleMenu
{
    private readonly string _title;
    private readonly string _exitText;
    private readonly Dictionary<int, (string Title, Action Handler)> _items = new();

    protected ConsoleMenu(string title, string exitText)
    {
        _title = title;
        _exitText = exitText;
    }

    
    protected void AddItem(int number, string title, Action handler)
    {
        _items[number] = (title, handler);
    }

    
    public void Run()
    {
        while (true)
        {
            PrintMenu();

            if (!ConsoleInput.TryReadInt("Выберите пункт: ", out int choice))
            {
                Console.WriteLine("Нужно ввести число из меню.");
                continue;
            }

            if (choice == 0)
            {
                return;
            }

            if (_items.TryGetValue(choice, out var item))
            {
                item.Handler();
            }
            else
            {
                Console.WriteLine("Такого пункта нет.");
            }
        }
    }

    private void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine($"=== {_title} ===");
        foreach (var pair in _items.OrderBy(p => p.Key))
        {
            Console.WriteLine($"{pair.Key}. {pair.Value.Title}");
        }
        Console.WriteLine($"0. {_exitText}");
    }
}