namespace HomeApplianceStore.Models;

// Одна продажа
public class Sale
{
    public int Number { get; set; }
    public DateTime SaleDate { get; set; }
    public int CategoryCode { get; set; }
    public int ProductCode { get; set; }
    public decimal Price { get; set; }
    public decimal InstallationPrice { get; set; }   
    public decimal WarrantyPrice { get; set; }     
    public string BuyerName { get; set; } = string.Empty;
    public decimal DiscountPercent { get; set; }
}
