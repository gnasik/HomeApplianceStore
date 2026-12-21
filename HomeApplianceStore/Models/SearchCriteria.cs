namespace HomeApplianceStore.Models;

// Параметры поиска
public class SearchCriteria
{
    public DateTime? DateFrom { get; private set; }
    public DateTime? DateTo { get; private set; }
    public string BuyerPart { get; private set; } 
    public int? CategoryCode { get; private set; }
    public string ProductPart { get; private set; } 


    public SearchCriteria(DateTime? dateFrom = null, DateTime? dateTo = null,
                          string buyerPart = "", int? categoryCode = null,
                          string productPart = "")
    {
        DateFrom = dateFrom;
        DateTo = dateTo;
        BuyerPart = buyerPart ?? string.Empty;
        CategoryCode = categoryCode;
        ProductPart = productPart ?? string.Empty;
    }
}