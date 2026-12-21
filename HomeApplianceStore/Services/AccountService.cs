using System;
using System.Linq;
using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Services;

    /// <summary>
    /// Учётные записи
    /// </summary>
    public class AccountService
    {
    public const string AdminLogin = "admin";

    private readonly DataStore store;

        public AccountService(DataStore store)
        {
            this.store = store;
        }

        /// <summary>
        /// Ищет учётную запись по логину без учёта регистра
        /// </summary>
        public Account? FindByLogin(string login)
        {
            return store.Accounts.FirstOrDefault(account =>
                string.Equals(account.Login, login, StringComparison.CurrentCultureIgnoreCase));
        }



        public bool IsLoginValid(string login)
        {
            return !string.IsNullOrWhiteSpace(login)
                && !login.Contains(' ')
                && login.Length <= AppSettings.LoginLength;
        }

        /// <summary>
        /// Пароль не пустой и не длиннее допустимого
        /// </summary>
        public bool IsPasswordValid(string password)
        {
            return !string.IsNullOrEmpty(password)
                && password.Length <= AppSettings.PasswordLength;
        }

       
        public bool IsLoginUnique(string login, string? exceptLogin = null)
        {
            return !store.Accounts.Any(account =>
                string.Equals(account.Login, login, StringComparison.CurrentCultureIgnoreCase)
                && !string.Equals(account.Login, exceptLogin, StringComparison.CurrentCultureIgnoreCase));
        }

        /// <summary>
        /// Запись администратора
        /// </summary>
        public bool IsAdministrator(Account account)
        {
            return string.Equals(account.Login, AdminLogin, StringComparison.CurrentCultureIgnoreCase);
        }

        public void Add(string login, string password)
        {
            store.Accounts.Add(new Account(login, password));
        }

        public void Update(Account target, string login, string password)
        {
            int index = store.Accounts.IndexOf(target);
            store.Accounts[index] = new Account(login, password);
        }

        public void Delete(Account target)
        {
            store.Accounts.Remove(target);
        }
    }
