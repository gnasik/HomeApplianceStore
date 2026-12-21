using HomeApplianceStore.Models;

namespace HomeApplianceStore.Interfaces;
// Контракт: любой класс, к-й проверяет логин и пароль
public interface ILogin
{
    Account? Login(string login, string password);
}
