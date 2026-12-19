using System;
using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Services;
using HomeApplianceStore.Storage;
using HomeApplianceStore.UI;

namespace HomeApplianceStore.Menus
{
    /// <summary>
    /// режим администратора просмотр, добавление, изменение и удаление учётных записей
    /// </summary>
    public class AdminMenu : ConsoleMenu
    {
        private const int NumberColumnWidth = 5;
        private const int LoginColumnWidth = 25;
        private const int TableWidth = 40;
        private const char PasswordMask = '*';

        private readonly DataStore store;
        private readonly AccountService accountService;

        public AdminMenu(DataStore store) : base("=== Режим администратора ===", "Выход")
        {
            this.store = store;
            accountService = new AccountService(store);

            AddItem(1, "Просмотр учётных записей", ViewAccounts);
            AddItem(2, "Добавить учётную запись", AddAccount);
            AddItem(3, "Изменить учётную запись", EditAccount);
            AddItem(4, "Удалить учётную запись", DeleteAccount);
            AddItem(5, "Справка о программе", HelpScreen.Show);
        }

        private void ViewAccounts()
        {
            PrintAccounts();
            WaitForEnter();
        }

        private void AddAccount()
        {
            string login = ConsoleInput.ReadText("Новый логин: ");
            if (!accountService.IsLoginValid(login))
            {
                Console.WriteLine($"Логин не может быть пустым, содержать пробелы или быть длиннее {AppSettings.LoginLength} символов.");
                WaitForEnter();
                return;
            }

            if (!accountService.IsLoginUnique(login))
            {
                Console.WriteLine("Такой логин уже есть.");
                WaitForEnter();
                return;
            }

            string password = ConsoleInput.ReadPassword("Пароль: ");
            if (!accountService.IsPasswordValid(password))
            {
                Console.WriteLine($"Пароль не может быть пустым и быть длиннее {AppSettings.PasswordLength} символов.");
                WaitForEnter();
                return;
            }

            if (!ConsoleInput.Confirm("Сохранить учётную запись?"))
            {
                Console.WriteLine("Учётная запись не сохранена.");
                WaitForEnter();
                return;
            }

            accountService.Add(login, password);
            store.Save();
            Console.WriteLine("Учётная запись добавлена.");
            WaitForEnter();
        }

        private void EditAccount()
        {
            Account? target = FindAccountOrReport();
            if (target == null)
            {
                WaitForEnter();
                return;
            }

            string newLogin = target.Login;
            if (!accountService.IsAdministrator(target))
            {
                string typedLogin = ConsoleInput.ReadText($"Новый логин (Enter — оставить «{target.Login}»): ");
                if (typedLogin.Length > 0)
                {
                    newLogin = typedLogin;
                }
            }

            if (!accountService.IsLoginValid(newLogin))
            {
                Console.WriteLine($"Логин не может быть пустым, содержать пробелы или быть длиннее {AppSettings.LoginLength} символов.");
                WaitForEnter();
                return;
            }

            if (!accountService.IsLoginUnique(newLogin, target.Login))
            {
                Console.WriteLine("Такой логин уже есть.");
                WaitForEnter();
                return;
            }

            string newPassword = ConsoleInput.ReadPassword("Новый пароль (Enter — оставить прежний): ");
            if (newPassword.Length == 0)
            {
                newPassword = target.Password;
            }

            if (!accountService.IsPasswordValid(newPassword))
            {
                Console.WriteLine($"Пароль не может быть длиннее {AppSettings.PasswordLength} символов.");
                WaitForEnter();
                return;
            }

            if (!ConsoleInput.Confirm("Сохранить изменения?"))
            {
                Console.WriteLine("Изменения не сохранены.");
                WaitForEnter();
                return;
            }

            accountService.Update(target, newLogin, newPassword);
            store.Save();
            Console.WriteLine("Учётная запись изменена.");
            WaitForEnter();
        }

        private void DeleteAccount()
        {
            Account? target = FindAccountOrReport();
            if (target == null)
            {
                WaitForEnter();
                return;
            }

            if (accountService.IsAdministrator(target))
            {
                Console.WriteLine("Нельзя удалить учётную запись администратора.");
                WaitForEnter();
                return;
            }

            if (!ConsoleInput.Confirm("Вы действительно хотите удалить запись?"))
            {
                Console.WriteLine("Удаление отменено.");
                WaitForEnter();
                return;
            }

            accountService.Delete(target);
            store.Save();
            Console.WriteLine("Учётная запись удалена.");
            WaitForEnter();
        }

        /// <summary>
        /// Спрашивает логин и ищет запись. Если записи нет, выводит сообщение.
        /// </summary>
        private Account? FindAccountOrReport()
        {
            string login = ConsoleInput.ReadText("Логин учётной записи: ");
            Account? account = accountService.FindByLogin(login);

            if (account == null)
            {
                Console.WriteLine("Учётная запись с таким логином не найдена.");
            }

            return account;
        }

        /// <summary>
        /// таблица учётных записей, пароль выводится звёздочками
        /// </summary>
        private void PrintAccounts()
        {
            Console.WriteLine();
            Console.WriteLine("№".PadRight(NumberColumnWidth) + "Логин".PadRight(LoginColumnWidth) + "Пароль");
            Console.WriteLine(new string('-', TableWidth));

            int number = 1;
            foreach (Account account in store.Accounts)
            {
                string masked = new string(PasswordMask, account.Password.Length);
                Console.WriteLine(number.ToString().PadRight(NumberColumnWidth)
                                + account.Login.PadRight(LoginColumnWidth)
                                + masked);
                number++;
            }

            Console.WriteLine($"Всего учётных записей: {store.Accounts.Count}");
        }

        private static void WaitForEnter()
        {
            Console.WriteLine("Нажмите Enter, чтобы продолжить...");
            Console.ReadLine();
        }
    }
}