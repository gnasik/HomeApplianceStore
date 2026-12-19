using System;
using System.Text;
using HomeApplianceStore.Menus;
using HomeApplianceStore.Models;
using HomeApplianceStore.Services;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore
{
   
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            DataStore store = new DataStore();
            store.Load();

            if (store.Accounts.Count == 0)
            {
                SeedData.Fill(store);
                store.Save();
                Console.WriteLine("Созданы тестовые данные.");
            }

            Account? account = new LoginMenu(new AuthService(store)).Run();
            if (account == null)
            {
                Console.WriteLine("Вход не выполнен. Программа завершена.");
                return;
            }

            if (new AccountService(store).IsAdministrator(account))
            {
                new AdminMenu(store).Run();
            }
            else
            {
                new MainMenu(store).Run();
            }

            Console.WriteLine("До свидания!");
        }
    }
}