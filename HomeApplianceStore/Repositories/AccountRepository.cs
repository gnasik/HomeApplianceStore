using HomeApplianceStore.Constants;
using HomeApplianceStore.Models;
using HomeApplianceStore.Storage;

namespace HomeApplianceStore.Repositories;

// Файл учётных записей: логин и пароль
public class AccountRepository : DirectAccessRepository<Account>
{
    private const string AccountsFile = "accounts.dat";
    public AccountRepository() : base(AccountsFile) { }

    protected override int RecordSize =>
        FixedText.ByteSize(AppSettings.LoginLength) + FixedText.ByteSize(AppSettings.PasswordLength);

    protected override void WriteRecord(BinaryWriter writer, Account item)
    {
        FixedText.Write(writer, item.Login, AppSettings.LoginLength);
        FixedText.Write(writer, item.Password, AppSettings.PasswordLength);
    }

    protected override Account ReadRecord(BinaryReader reader)
    {
        return new Account(
            FixedText.Read(reader, AppSettings.LoginLength),
            FixedText.Read(reader, AppSettings.PasswordLength));
    }
}