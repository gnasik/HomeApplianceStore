namespace HomeApplianceStore.Models;

// Учётная запись для входа в программу
public class Account
{
    public string Login { get; private set; }
    public string Password { get; private set; }


    public Account(string login, string password)
    {
        Login = login;
        Password = password;
    }
}
