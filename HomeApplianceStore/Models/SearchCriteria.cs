namespace HomeApplianceStore.Models;

// Параметры поиска
public class SearchCriteria
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string BuyerPart { get; set; } = string.Empty;
    public int? CategoryCode { get; set; }
    public string ProductPart { get; set; } = string.Empty;
}