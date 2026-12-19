using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Services;
using HomeApplianceStore.UI;

namespace HomeApplianceStore.Menus;


public class LoginMenu
{
    private readonly AuthService _authService;

    public LoginMenu(AuthService authService)
    {
        _authService = authService;
    }

   
    public Account? Run()
    {
        Console.WriteLine("=== Магазин бытовой техники \"Домашний труд\" ===");

        for (int attempt = 1; attempt <= AppSettings.MaxLoginAttempts; attempt++)
        {
            string login = ConsoleInput.ReadText("Логин: ");
            string password = ConsoleInput.ReadPassword("Пароль: ");

            Account? account = _authService.Login(login, password);
            if (account != null)
            {
                Console.WriteLine($"Добро пожаловать, {account.Login}!");
                return account;
            }

            Console.WriteLine($"Неверный логин или пароль. Осталось попыток: {AppSettings.MaxLoginAttempts - attempt}");
        }

        return null;
    }
}