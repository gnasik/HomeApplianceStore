namespace HomeApplianceStore.Models;

// Категория товара 
public class Category
{
    public int Code { get; private set; }
    public string Name { get; private set; } 


    public Category(int code, string name)
    {
        Code = code;
        Name = name;
    }
}