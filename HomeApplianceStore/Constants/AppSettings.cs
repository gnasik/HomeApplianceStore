namespace HomeApplianceStore.Constants;

// настройки программы 
public static class AppSettings
{
    
    public const string DataFolder = "Data";
    public const string ReportsFolder = "Reports";

   
    public const string CategoriesFile = "categories.dat";
    public const string ProductsFile = "products.dat";
    public const string SalesFile = "sales.dat";
    public const string AccountsFile = "accounts.dat";

    
    public const int CategoryNameLength = 30;
    public const int ProductNameLength = 40;
    public const int BuyerNameLength = 50;
    public const int LoginLength = 20;
    public const int PasswordLength = 20;

    
    public const int IntSize = 4;
    public const int LongSize = 8;
    public const int DecimalSize = 16;
    public const int CharSize = 2;

    
    public const string AdminLogin = "admin";
    public const int MaxLoginAttempts = 3;
    public const string DateFormat = "dd.MM.yyyy";
    public const decimal PercentBase = 100m;
    public const int MoneyDecimals = 2;
}