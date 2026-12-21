namespace HomeApplianceStore.Models;

// Одна продажа
public class Sale
{
    public int Number { get; private set; }
    public DateTime SaleDate { get; private set; }
    public int CategoryCode { get; private set; }
    public int ProductCode { get; private set; }
    public decimal Price { get; private set; }
    public decimal InstallationPrice { get; private set; }   
    public decimal WarrantyPrice { get; private set; }     
    public string BuyerName { get; private set; } 
    public decimal DiscountPercent { get; private set; }

    public Sale(int number, DateTime saleDate, int categoryCode, int productCode, decimal price, decimal installationPrice, decimal warrantyPrice, string buyerName, decimal discountPercent)
    {
        Number = number;
        SaleDate = saleDate;
        CategoryCode = categoryCode;
        ProductCode = productCode;
        Price = price;
        InstallationPrice = installationPrice;
        WarrantyPrice = warrantyPrice;
        BuyerName = buyerName;
        DiscountPercent = discountPercent;
    }
}
