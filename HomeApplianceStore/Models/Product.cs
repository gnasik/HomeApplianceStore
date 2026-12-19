namespace HomeApplianceStore.Models;

// Наименование товара
public class Product
{
    public int Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CategoryCode { get; set; }
}
