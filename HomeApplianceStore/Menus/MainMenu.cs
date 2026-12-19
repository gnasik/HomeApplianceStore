using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Menus;


public class MainMenu : ConsoleMenu
{
    public MainMenu(DataStore store) : base("Главное меню", "Выход")
    {
        var salesMenu = new SalesMenu(store);
        var referenceMenu = new ReferenceMenu(store);
        var processMenu = new ProcessMenu(store);

        AddItem(1, "Продажи", salesMenu.Run);
        AddItem(2, "Справочники", referenceMenu.Run);
        AddItem(3, "Обработка: поиск и сортировка", processMenu.Run);
        AddItem(4, "Справка о программе", HelpScreen.Show);
    }
}