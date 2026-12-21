using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;
using HomeApplianceStore.Interfaces;

namespace HomeApplianceStore.Services;

// Проверка логина и пароля по списку учётных записей
public class AuthService : ILogin
{
    private readonly DataStore _store;

    public AuthService(DataStore store)
    {
        _store = store;
    }

    
    public Account? Login(string login, string password)
    {
        return _store.Accounts.FirstOrDefault(a => a.Login == login && a.Password == password);
    }
}