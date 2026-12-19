using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;

namespace HomeApplianceStore.Storage;

// Файл учётных записей: логин и пароль
public class AccountRepository : DirectAccessRepository<Account>
{
    public AccountRepository() : base(AppSettings.AccountsFile) { }

    protected override int RecordSize =>
        FixedText.ByteSize(AppSettings.LoginLength) + FixedText.ByteSize(AppSettings.PasswordLength);

    protected override void WriteRecord(BinaryWriter writer, Account item)
    {
        FixedText.Write(writer, item.Login, AppSettings.LoginLength);
        FixedText.Write(writer, item.Password, AppSettings.PasswordLength);
    }

    protected override Account ReadRecord(BinaryReader reader)
    {
        return new Account
        {
            Login = FixedText.Read(reader, AppSettings.LoginLength),
            Password = FixedText.Read(reader, AppSettings.PasswordLength)
        };
    }
}