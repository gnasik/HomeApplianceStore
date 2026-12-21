using HomeApplianceStore.Interfaces;
using HomeApplianceStore.Models;
using HomeApplianceStore.UI;

namespace HomeApplianceStore.Menus;
// Меню входа: спрашивает логин и пароль
public class LoginMenu
{
    // Сколько раз можно ввести логин и пароль
    private const int MaxLoginAttempts = 3;

    private readonly ILogin _authService;

    public LoginMenu(ILogin authService)
    {
        _authService = authService;
    }

    public Account? Run()
    {
        Console.WriteLine("=== Магазин бытовой техники \"Домашний труд\" ===");

        for (int attempt = 1; attempt <= MaxLoginAttempts; attempt++)
        {
            string login = ConsoleInput.ReadText("Логин: ");
            string password = ConsoleInput.ReadPassword("Пароль: ");

            Account? account = _authService.Login(login, password);
            if (account != null)
            {
                return account;
            }

            Console.WriteLine($"Неверный логин или пароль. Осталось попыток: {MaxLoginAttempts - attempt}");
        }

        return null;
    }
}