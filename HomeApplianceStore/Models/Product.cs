namespace HomeApplianceStore.Models;

// Наименование товара
public class Product
{
    public int Code { get; private set; }
    public string Name { get; private set; } 
    public int CategoryCode { get; private set; }


    public Product (int code, string name, int categoryCode)
    {
        Code = code;
        Name = name;
        CategoryCode = categoryCode;
    }
}
